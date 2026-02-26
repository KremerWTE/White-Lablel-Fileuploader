# Claude Prompt: Enhanced Professional Upload Portal

You are an expert .NET Core full-stack developer. Build a modern, highly professional dark-mode web portal for WTE Solutions, allowing clients to securely upload large files. The portal must be branded with this logo:  
`https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png`  
on a sleek dark background, with clean fonts and card-style UI.

## Functional Requirements

- **Landing Page:**  
  Prompt user to enter their email address. Validate email format in real time (show inline errors).
- **Upload Page:**  
  After email is submitted, show a secure upload form. No login or authentication required beyond email entry.  
  - Show client email at the top, masked for privacy (e.g., e***@example.com).
  - Include an input field for "Notes about the file" so the user can send context with the upload.
  - File input must accept very large files (up to 5GB); show drag-and-drop support and progress bar.
  - Validate file types (configurable: start with PDF, DOCX, XLSX, JPG, PNG, ZIP).
  - Allow only one file per upload session.
  - **Enhancement:** Each file uploaded gets a GUID (globally unique identifier) appended to the file name before being saved to S3, so users uploading files with the same name do not overwrite each other.
  - Each successful upload triggers:
	- A confirmation message + branded email to the uploading client (via SocketLabs).
	- A visually professional email notification sent to `sales@wte.net` with details about the upload (filename, sender, notes).

## Technical Details

- **File Storage:**
  - Store uploaded files in the specified Amazon S3 bucket using AWS SDK for secure transfer.
  - Appended GUID ensures filename uniqueness.
  - Configurable area for S3 credentials:
	- S3 Bucket Name
	- Access Key
	- Secret Key
	- Region
- **Database Logging:**
  - Log each upload in SQL Server database named `WTEClientMgmt`.
  - Table design:
	- `Uploads`:
	  - UploadID (PK, GUID)
	  - Email (VARCHAR)
	  - FileName (VARCHAR, includes GUID)
	  - FileSize (BIGINT)
	  - Notes (TEXT)
	  - UploadDate (DATETIME)
	  - S3Path (VARCHAR)
	  - IPAddress (VARCHAR)
	  - Domain (extracted from client email)
	- **Cross Reference Table**:
	  - `ClientDomains`:
		- DomainID (PK, GUID)
		- DomainName (e.g., acme.com)
	  - Each file record linked to its client domain (so files from john@acme.com and sue@acme.com both list under Acme client).
  - Configurable DB credentials:
	- Server: 10.100.1.87
	- DB Name: WTEFileMgr
	- User: WteFileApp
	- Password: 0neStrongP@ssw0rd###

- **Email Notification (SocketLabs):**
  - On successful upload, send branded confirmation email (HTML, via SocketLabs SMTP) to uploader.
  - Send a visually professional, branded email to `sales@wte.net` with upload details (including uploader, notes, file GUID, and timestamp).
  - Configurable SMTP:
common module using SocketLabs. 
  "Email": {
	"SmtpHost": "smtp.example.com",
	"SmtpPort": "587",
	"SmtpUser": "YOUR_SMTP_USER",
	"SmtpPassword": "YOUR_DB_PASSWORD",
	"FromAddress": "reports@wte.com"

## Admin Portal Requirements

- **Online Admin Portal:**  
  Secure admin login (recommend passwordless email code as in prior prompt).  
  Admins can:
  - View all uploaded files
  - Filter by client domain (acme.com, bobsfoods.com, etc.)
  - Download files
  - View notes attached with each upload
  - View full audit log (timestamp, uploader, filename w/GUID, notes, S3 path)

## UI/UX Requirements

- Professional, clean dark-mode interface.
- Use provided logo, ensure it looks crisp on dark backgrounds.
- Primary action buttons styled for strong calls-to-action.
- Show upload progress and errors (timeout, file too large, invalid file type).
- Confirmation modal after upload with friendly messaging ("Thank you! Your file has been securely received.").
- Responsive for mobile.

## Implementation Rules

- Use ASP.NET Core MVC or Razor Pages for UI.
- Use C# for backend logic.
- AWS SDK for .NET for S3 functionality.
- Entity Framework/Core for DB logging.
- Integrate SocketLabs for email via SMTP.
- All credentials loaded via secure configuration/appsettings.json (provide placeholders).
- Never show internal errors or stack traces to users—handle gracefully.

## Notes

- Explicitly document placeholder areas for S3, DB, and email credentials.
- Use strong input validation (client and server).
- All user flows must look extremely professional and match the brand style.
- Include clear code comments for maintainability.
- Briefly document steps for configuring S3, SQL connection string, and SMTP in appsettings.json.

---

This Markdown file gives Claude all the context needed to generate a production-grade codebase for your client upload portal and integrated admin dashboard.
