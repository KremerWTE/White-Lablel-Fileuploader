(function () {
    const fileInput = document.getElementById('fileInput');
    const dropZone = document.getElementById('dropZone');
    const uploadForm = document.getElementById('uploadForm');
    const progressContainer = document.getElementById('progressContainer');
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');
    const uploadButton = document.getElementById('uploadButton');
    const errorMessage = document.getElementById('errorMessage');
    const successModal = document.getElementById('successModal');
    const emailToggle = document.getElementById('emailToggle');
    const maskedEmail = document.getElementById('maskedEmail');
    const fullEmail = document.getElementById('fullEmail');

    let selectedFile = null;
    const maxFileSize = parseInt(uploadForm.dataset.maxFileSize);
    const allowedExtensions = uploadForm.dataset.allowedExtensions.split(',');

    // Email visibility toggle
    emailToggle.addEventListener('click', function () {
        const isHidden = maskedEmail.style.display !== 'none';
        maskedEmail.style.display = isHidden ? 'none' : 'inline';
        fullEmail.style.display = isHidden ? 'inline' : 'none';
        emailToggle.textContent = isHidden ? '👁️' : '🔒';
    });

    // File input change
    fileInput.addEventListener('change', function (e) {
        handleFile(e.target.files[0]);
    });

    // Drag and drop
    dropZone.addEventListener('click', function () {
        fileInput.click();
    });

    dropZone.addEventListener('dragover', function (e) {
        e.preventDefault();
        dropZone.classList.add('drag-over');
    });

    dropZone.addEventListener('dragleave', function () {
        dropZone.classList.remove('drag-over');
    });

    dropZone.addEventListener('drop', function (e) {
        e.preventDefault();
        dropZone.classList.remove('drag-over');
        handleFile(e.dataTransfer.files[0]);
    });

    // Form submission
    uploadForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        if (!selectedFile) {
            showError('Please select a file to upload');
            return;
        }

        await uploadFile();
    });

    function handleFile(file) {
        if (!file) return;

        // Validate file extension
        const extension = '.' + file.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(extension)) {
            showError(`File type not allowed. Allowed types: ${allowedExtensions.join(', ')}`);
            return;
        }

        // Validate file size
        if (file.size > maxFileSize) {
            showError('File exceeds 5GB maximum size');
            return;
        }

        selectedFile = file;
        document.getElementById('fileName').textContent = file.name;
        document.getElementById('fileSize').textContent = formatFileSize(file.size);
        document.getElementById('fileInfo').style.display = 'block';
        hideError();
    }

    // Determine content type from file
    function getContentType(file) {
        // First, try to use browser-detected type
        if (file.type && file.type !== '') {
            return file.type;
        }

        // Fallback: determine from file extension
        const extension = ('.' + file.name.split('.').pop().toLowerCase());

        const mimeTypes = {
            // Documents
            '.pdf': 'application/pdf',
            '.doc': 'application/msword',
            '.docx': 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
            '.xls': 'application/vnd.ms-excel',
            '.xlsx': 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
            '.ppt': 'application/vnd.ms-powerpoint',
            '.pptx': 'application/vnd.openxmlformats-officedocument.presentationml.presentation',
            '.odt': 'application/vnd.oasis.opendocument.text',
            '.ods': 'application/vnd.oasis.opendocument.spreadsheet',
            '.odp': 'application/vnd.oasis.opendocument.presentation',

            // Images
            '.jpg': 'image/jpeg',
            '.jpeg': 'image/jpeg',
            '.png': 'image/png',
            '.gif': 'image/gif',
            '.bmp': 'image/bmp',
            '.webp': 'image/webp',
            '.svg': 'image/svg+xml',
            '.ico': 'image/x-icon',
            '.tif': 'image/tiff',
            '.tiff': 'image/tiff',

            // Text
            '.txt': 'text/plain',
            '.md': 'text/markdown',
            '.csv': 'text/csv',
            '.xml': 'text/xml',
            '.json': 'application/json',
            '.html': 'text/html',
            '.htm': 'text/html',
            '.css': 'text/css',
            '.js': 'application/javascript',
            '.rtf': 'application/rtf',
            '.sql': 'application/sql',

            // Archives
            '.zip': 'application/zip',
            '.7z': 'application/x-7z-compressed',
            '.rar': 'application/vnd.rar',
            '.tar': 'application/x-tar',
            '.gz': 'application/gzip',
            '.bz2': 'application/x-bzip2',

            // Media
            '.mp3': 'audio/mpeg',
            '.wav': 'audio/wav',
            '.mp4': 'video/mp4',
            '.avi': 'video/x-msvideo',
            '.mov': 'video/quicktime',
            '.wmv': 'video/x-ms-wmv',
            '.flv': 'video/x-flv',
            '.mkv': 'video/x-matroska'
        };

        return mimeTypes[extension] || 'application/octet-stream';
    }

    async function uploadFile() {
        try {
            uploadButton.disabled = true;
            progressContainer.style.display = 'block';
            updateProgress(0, 'Preparing upload...');

            const notes = document.getElementById('notes').value;

            // Determine content type (browser type or fallback to extension-based detection)
            const contentType = getContentType(selectedFile);
            console.log('File:', selectedFile.name, 'Content-Type:', contentType);

            // Step 1: Get pre-signed URL from server
            updateProgress(5, 'Getting upload URL...');
            const urlResponse = await getPresignedUrl(selectedFile.name, contentType);

            if (!urlResponse.presignedUrl) {
                throw new Error('Failed to get upload URL');
            }

            console.log('Pre-signed URL received for:', urlResponse.fileName);

            // Step 2: Upload file directly to S3 with timing
            updateProgress(10, 'Uploading to S3...');
            const uploadStartTime = Date.now();
            await uploadToS3(urlResponse.presignedUrl, selectedFile, contentType);
            const uploadEndTime = Date.now();
            const uploadDurationMs = uploadEndTime - uploadStartTime;

            // Calculate upload speed (MB/s)
            const fileSizeMB = selectedFile.size / (1024 * 1024);
            const uploadDurationSeconds = uploadDurationMs / 1000;
            const uploadSpeedMBps = fileSizeMB / uploadDurationSeconds;

            console.log('File uploaded to S3 successfully');
            console.log(`Upload Performance: ${fileSizeMB.toFixed(2)} MB in ${uploadDurationMs}ms (${uploadSpeedMBps.toFixed(2)} MB/s)`);

            // Step 3: Complete upload by saving metadata to database with timing metrics
            updateProgress(95, 'Finalizing upload...');
            await completeUpload({
                fileName: urlResponse.fileName,
                originalFileName: selectedFile.name,
                fileSize: selectedFile.size,
                notes: notes || null,
                s3Path: urlResponse.s3Path,
                uploadStartTime: new Date(uploadStartTime).toISOString(),
                uploadEndTime: new Date(uploadEndTime).toISOString(),
                uploadDurationMs: uploadDurationMs,
                uploadSpeedMBps: uploadSpeedMBps
            });

            updateProgress(100, 'Upload complete!');
            showSuccessModal();
        } catch (error) {
            console.error('Upload error:', error);
            showError(error.message || 'Upload failed. Please try again or contact support.');
            uploadButton.disabled = false;
            progressContainer.style.display = 'none';
        }
    }

    // Step 1: Get pre-signed URL from server
    async function getPresignedUrl(fileName, contentType) {
        try {
            const response = await fetch('/Api/GetPresignedUrl', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    fileName: fileName,
                    contentType: contentType
                })
            });

            if (!response.ok) {
                const errorData = await response.json().catch(() => ({}));
                throw new Error(errorData.error || `Failed to get upload URL (${response.status})`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error getting pre-signed URL:', error);
            throw error;
        }
    }

    // Step 2: Upload file directly to S3
    function uploadToS3(presignedUrl, file, contentType) {
        return new Promise((resolve, reject) => {
            const xhr = new XMLHttpRequest();

            xhr.upload.addEventListener('progress', function (e) {
                if (e.lengthComputable) {
                    // Progress from 10% to 95% (we reserve 0-10% for getting URL, 95-100% for completion)
                    const percentComplete = Math.round(10 + ((e.loaded / e.total) * 85));
                    updateProgress(percentComplete, `Uploading... ${Math.round((e.loaded / e.total) * 100)}%`);
                }
            });

            xhr.addEventListener('load', function () {
                console.log('S3 Response Status:', xhr.status);

                if (xhr.status === 200) {
                    resolve();
                } else {
                    const errorMsg = `S3 upload failed with status ${xhr.status}`;
                    console.error(errorMsg, 'Response:', xhr.responseText);
                    reject(new Error(errorMsg));
                }
            });

            xhr.addEventListener('error', function () {
                console.error('Network error during S3 upload');
                reject(new Error('Network error during upload to S3'));
            });

            xhr.addEventListener('abort', function () {
                console.error('S3 upload aborted');
                reject(new Error('Upload was cancelled'));
            });

            console.log('Uploading file directly to S3 - File:', file.name, 'Size:', file.size, 'Content-Type:', contentType);

            xhr.open('PUT', presignedUrl);
            // IMPORTANT: Use the same content type that was used to generate the pre-signed URL
            xhr.setRequestHeader('Content-Type', contentType);
            xhr.send(file);
        });
    }

    // Step 3: Complete upload by saving metadata
    async function completeUpload(uploadData) {
        try {
            const response = await fetch('/Api/CompleteUpload', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(uploadData)
            });

            if (!response.ok) {
                const errorData = await response.json().catch(() => ({}));
                throw new Error(errorData.error || `Failed to complete upload (${response.status})`);
            }

            const result = await response.json();

            if (!result.success) {
                throw new Error('Upload completion failed');
            }

            return result;
        } catch (error) {
            console.error('Error completing upload:', error);
            throw error;
        }
    }

    function updateProgress(percent, text) {
        progressFill.style.width = percent + '%';
        progressText.textContent = text;
    }

    function showError(message) {
        errorMessage.textContent = message;
        errorMessage.style.display = 'block';
    }

    function hideError() {
        errorMessage.style.display = 'none';
    }

    function showSuccessModal() {
        successModal.style.display = 'block';
    }

    window.closeSuccessModal = function () {
        window.location.href = '/';
    };

    function formatFileSize(bytes) {
        const sizes = ['B', 'KB', 'MB', 'GB'];
        if (bytes === 0) return '0 B';
        const i = Math.floor(Math.log(bytes) / Math.log(1024));
        return Math.round(bytes / Math.pow(1024, i) * 100) / 100 + ' ' + sizes[i];
    }
})();
