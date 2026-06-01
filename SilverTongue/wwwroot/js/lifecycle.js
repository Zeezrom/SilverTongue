// Browser lifecycle hooks for SilverTongue
// Handles beforeunload event to trigger final auto-save

window.silverTongueLifecycle = {
    // Store reference to .NET object for callbacks
    dotNetReference: null,

    // Initialize lifecycle hooks with .NET callback reference
    initialize: function (dotNetObjectReference) {
        this.dotNetReference = dotNetObjectReference;

        // Register beforeunload event handler
        // Note: Cannot use async/await here - browsers don't wait for promises in beforeunload
        // Fire-and-forget pattern is the only reliable option
        window.addEventListener('beforeunload', (e) => {
            if (this.dotNetReference) {
                try {
                    // Trigger final save in .NET (fire-and-forget)
                    this.dotNetReference.invokeMethodAsync('PerformFinalSaveAsync');
                } catch (error) {
                    console.error('Error during final save:', error);
                }
            }
        });

        console.log('SilverTongue lifecycle hooks initialized');
    },

    // Cleanup lifecycle hooks
    dispose: function () {
        // Note: beforeunload listeners are automatically cleaned up when page unloads
        this.dotNetReference = null;
        console.log('SilverTongue lifecycle hooks disposed');
    }
};
