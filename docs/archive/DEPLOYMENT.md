# WTE File Upload Portal - Deployment Guide

## Pre-Deployment Checklist

- [ ] SQL Server database created and schema.sql executed
- [ ] S3 bucket created with appropriate permissions
- [ ] SocketLabs SMTP credentials obtained
- [ ] SSL certificate ready (for production HTTPS)
- [ ] First admin user inserted into database

## Deployment Options

### Option 1: IIS (Windows Server)

**Step 1: Publish Application**

```bash
dotnet publish -c Release -o ./publish
```

**Step 2: Configure IIS**

1. Install ASP.NET Core Hosting Bundle
2. Create new website in IIS Manager
3. Set physical path to `./publish` folder
4. Configure application pool (No Managed Code)
5. Bind to port 443 with SSL certificate

**Step 3: Configure appsettings.json**

Copy production settings to `./publish/appsettings.json`

**Step 4: Start Application**

Start website in IIS Manager

### Option 2: Azure App Service

**Step 1: Create Azure Resources**

```bash
az group create --name wte-fileuploader-rg --location eastus
az appservice plan create --name wte-plan --resource-group wte-fileuploader-rg --sku B1
az webapp create --name wte-fileuploader --resource-group wte-fileuploader-rg --plan wte-plan
```

**Step 2: Configure Application Settings**

Set environment variables in Azure Portal:
- ConnectionStrings__DefaultConnection
- AWS__AccessKey
- AWS__SecretKey
- Email__SmtpPassword

**Step 3: Deploy Application**

```bash
dotnet publish -c Release
cd bin/Release/net8.0/publish
az webapp deployment source config-zip --resource-group wte-fileuploader-rg --name wte-fileuploader --src ./publish.zip
```

### Option 3: Docker

**Step 1: Create Dockerfile**

See `Dockerfile` in repository root

**Step 2: Build Image**

```bash
docker build -t wte-fileuploader .
```

**Step 3: Run Container**

```bash
docker run -d -p 80:80 -p 443:443 --env-file .env wte-fileuploader
```

## Post-Deployment

### 1. Verify Database Connection

Check logs for database connection success

### 2. Test Upload Flow

1. Navigate to landing page
2. Upload test file
3. Verify file in S3
4. Check email delivery

### 3. Test Admin Portal

1. Navigate to /Admin/Login
2. Request OTP code
3. Verify dashboard access
4. Test file download

### 4. Configure Monitoring

- Set up log aggregation (e.g., Azure Monitor, Seq)
- Configure alerts for errors
- Monitor S3 upload success rates

## Troubleshooting

**Database Connection Errors:**
- Verify firewall allows connection to SQL Server
- Check connection string credentials

**S3 Upload Failures:**
- Verify AWS credentials and bucket permissions
- Check bucket region matches configuration

**Email Not Sending:**
- Verify SocketLabs credentials
- Check SMTP port 587 is not blocked by firewall

## Security Hardening

- [ ] Rotate AWS credentials after initial deployment
- [ ] Store secrets in Azure Key Vault or AWS Secrets Manager
- [ ] Enable SQL Server encryption (TLS)
- [ ] Configure Web Application Firewall (WAF)
- [ ] Set up DDoS protection
- [ ] Regular security updates for dependencies

## Maintenance

**Weekly:**
- Review application logs for errors
- Monitor database size

**Monthly:**
- Update NuGet packages
- Review S3 costs and storage usage
- Audit admin user list

**Quarterly:**
- Security vulnerability assessment
- Performance optimization review
