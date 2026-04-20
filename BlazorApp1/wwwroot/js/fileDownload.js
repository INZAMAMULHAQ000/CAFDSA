// File download helper for Blazor
window.downloadFile = function (fileName, contentStreamReference) {
    return new Promise((resolve, reject) => {
        contentStreamReference.arrayBuffer().then(arrayBuffer => {
            const blob = new Blob([arrayBuffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
            const url = URL.createObjectURL(blob);
            const anchorElement = document.createElement('a');
            anchorElement.href = url;
            anchorElement.download = fileName;
            anchorElement.click();
            URL.revokeObjectURL(url);
            resolve();
        }).catch(error => {
            reject(error);
        });
    });
};
