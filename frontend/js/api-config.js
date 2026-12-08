window.gameflowApi = {
    baseUrl: "http://localhost:5240",

    endpoint(path) {
        return `${this.baseUrl}${path}`;
    }
};
