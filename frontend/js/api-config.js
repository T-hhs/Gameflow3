window.gameflowApi = {
    baseUrl: `http://${window.location.hostname}:5240`,

    endpoint(path) {
        return `${this.baseUrl}${path}`;
    }
};
