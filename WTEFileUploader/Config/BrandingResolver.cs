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
                var email = httpContextAccessor.HttpContext?.Session.GetString("UserEmail");
                if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                    return global;

                var domain = email.Split('@')[1].ToLowerInvariant();
                var record = db.ClientDomains.FirstOrDefault(d => d.DomainName == domain);
                if (record == null)
                    return global;

                return new BrandingSettings
                {
                    CompanyName          = record.BrandingCompanyName  ?? global.CompanyName,
                    LogoUrl              = record.BrandingLogoUrl       ?? global.LogoUrl,
                    LogoAlt              = record.BrandingLogoAlt       ?? global.LogoAlt,
                    SupportEmail         = record.BrandingSupportEmail  ?? global.SupportEmail,
                    PortalName           = record.BrandingPortalName    ?? global.PortalName,
                    AdminEmailPlaceholder = global.AdminEmailPlaceholder,
                };
            }
            catch
            {
                return global;
            }
        });
    }

    public BrandingSettings Value => _resolved.Value;
}
