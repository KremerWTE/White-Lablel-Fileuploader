using Microsoft.Extensions.Options;
using WTEFileUploader.Data;

namespace WTEFileUploader.Config;

public class BrandingResolver : IBrandingResolver
{
    private readonly Lazy<BrandingSettings> _resolved;

    public BrandingResolver(
        IHttpContextAccessor httpContextAccessor,
        ApplicationDbContext db,
        IOptions<BrandingSettings> globalOptions)
    {
        _resolved = new Lazy<BrandingSettings>(() =>
        {
            var global = globalOptions.Value;
            try
            {
                var ctx = httpContextAccessor.HttpContext;

                // Priority 1: user has a session email — use its domain
                var email = ctx?.Session.GetString("UserEmail");
                if (!string.IsNullOrWhiteSpace(email) && email.Contains('@'))
                {
                    var emailDomain = email.Split('@')[1].ToLowerInvariant();
                    var emailRecord = db.ClientDomains.FirstOrDefault(d => d.DomainName == emailDomain);
                    if (emailRecord != null)
                        return BuildSettings(emailRecord, global);
                }

                // Priority 2: match the HTTP Host header (subdomain routing)
                // Supports exact match (hipaadocs.com) and subdomain (upload.hipaadocs.com)
                var host = ctx?.Request.Host.Host?.ToLowerInvariant();
                if (!string.IsNullOrWhiteSpace(host))
                {
                    // Try exact host match first
                    var hostRecord = db.ClientDomains.FirstOrDefault(d => d.DomainName == host);
                    if (hostRecord != null)
                        return BuildSettings(hostRecord, global);

                    // Try stripping one leading label: upload.hipaadocs.com → hipaadocs.com
                    var dotIndex = host.IndexOf('.');
                    if (dotIndex > 0)
                    {
                        var baseDomain = host[(dotIndex + 1)..];
                        var baseRecord = db.ClientDomains.FirstOrDefault(d => d.DomainName == baseDomain);
                        if (baseRecord != null)
                            return BuildSettings(baseRecord, global);
                    }
                }

                return global;
            }
            catch
            {
                return globalOptions.Value;
            }
        });
    }

    public BrandingSettings Value => _resolved.Value;

    private static BrandingSettings BuildSettings(Data.Models.ClientDomain record, BrandingSettings global) =>
        new()
        {
            CompanyName           = record.BrandingCompanyName  ?? global.CompanyName,
            LogoUrl               = record.BrandingLogoUrl       ?? global.LogoUrl,
            LogoAlt               = record.BrandingLogoAlt       ?? global.LogoAlt,
            SupportEmail          = record.BrandingSupportEmail  ?? global.SupportEmail,
            PortalName            = record.BrandingPortalName    ?? global.PortalName,
            AdminEmailPlaceholder = global.AdminEmailPlaceholder,
        };
}
