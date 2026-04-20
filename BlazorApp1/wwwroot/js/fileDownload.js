// File download helper for Blazor
window.downloadFileFromBytes = function (fileName, byteData) {
    try {
        console.log("downloadFileFromBytes called with:", fileName, "data length:", byteData ? byteData.length : "null");
        
        // Create a Uint8Array from the byte array
        const uint8Array = new Uint8Array(byteData);
        console.log("Uint8Array created, length:", uint8Array.length);
        
        // Create blob with correct MIME type for Excel
        const blob = new Blob([uint8Array], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
        console.log("Blob created, size:", blob.size);
        
        // Create download URL
        const url = URL.createObjectURL(blob);
        console.log("Object URL created:", url);
        
        // Create temporary anchor element
        const anchorElement = document.createElement('a');
        anchorElement.href = url;
        anchorElement.download = fileName;
        anchorElement.style.display = 'none';
        
        // Add to DOM
        document.body.appendChild(anchorElement);
        console.log("Anchor element added to DOM");
        
        // Trigger download
        anchorElement.click();
        console.log("Click triggered");
        
        // Small delay before cleanup
        setTimeout(() => {
            document.body.removeChild(anchorElement);
            URL.revokeObjectURL(url);
            console.log("Cleanup completed");
        }, 100);
        
    } catch (error) {
        console.error("Error in downloadFileFromBytes:", error);
        alert("Failed to download file: " + error.message);
        throw error;
    }
};
