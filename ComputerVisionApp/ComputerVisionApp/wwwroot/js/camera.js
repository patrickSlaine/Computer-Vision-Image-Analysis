window.cameraInterop = {
    startVideo: async function (videoElementId) {
        const video = document.getElementById(videoElementId);
        const stream = await navigator.mediaDevices.getUserMedia({ 
            video: { facingMode: "environment" }, // Prefers rear camera on phones; falls back to webcam on desktop
            audio: false 
        });
        video.srcObject = stream;
        await video.play();
    },

    capturePhotoStream: function (videoElementId, canvasElementId) {
        const video = document.getElementById(videoElementId);
        const canvas = document.getElementById(canvasElementId);
        
        canvas.width = video.videoWidth;
        canvas.height = video.videoHeight;
        
        const context = canvas.getContext('2d');
        context.drawImage(video, 0, 0, canvas.width, canvas.height);

        // Return a Promise that resolves to a Blob for Blazor's IJSStreamReference
        return new Promise((resolve) => {
            canvas.toBlob((blob) => {
                resolve(blob);
            }, 'image/jpeg', 0.85);
        });
    },

    stopVideo: function (videoElementId) {
        const video = document.getElementById(videoElementId);
        if (video && video.srcObject) {
            video.srcObject.getTracks().forEach(track => track.stop());
            video.srcObject = null;
        }
    }
};
