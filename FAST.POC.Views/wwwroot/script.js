function toggleFullscreen() {
    if (!document.fullscreenElement) {
        document.documentElement.requestFullscreen().catch(err => {
            console.error(`Error attempting to enable fullscreen: ${err.message}`);
        });
    } else {
        if (document.exitFullscreen) {
            document.exitFullscreen();
        }
    }
}

function registerFullscreenHandler(dotNetHelper) {
    document.addEventListener('fullscreenchange', () => {
        dotNetHelper.invokeMethodAsync('UpdateFullscreenState', 
            !!Edocument.fullscreenElement);
    });
}
