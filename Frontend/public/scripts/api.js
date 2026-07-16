const BASE_URL = "http://localhost:3000";

// Generic GET
function get(endpoint) {
    return fetch(`${BASE_URL}/${endpoint}`)
        .then(res => res.json());
}

// Generic POST
function post(endpoint, data) {
    return fetch(`${BASE_URL}/${endpoint}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    }).then(res => res.json());
}

// Generic DELETE
function del(endpoint) {
    return fetch(`${BASE_URL}/${endpoint}`, {
        method: "DELETE"
    });
}