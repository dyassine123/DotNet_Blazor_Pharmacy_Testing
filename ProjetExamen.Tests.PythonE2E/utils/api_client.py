import requests

class ApiClient:
    def __init__(self, base_url="http://localhost:5102"):
        self.base_url = base_url
        self.token = None

    def login(self, email, password):
        """Authenticates and stores the JWT token."""
        url = f"{self.base_url}/api/Auth/login"
        payload = {"email": email, "password": password}
        response = requests.post(url, json=payload)
        
        if response.status_code == 200:
            data = response.json()
            # Assuming the token is in the 'token' field, adjust based on actual LoginDTO
            self.token = data.get("token")
            return True
        return False

    def _get_headers(self):
        headers = {"Content-Type": "application/json"}
        if self.token:
            headers["Authorization"] = f"Bearer {self.token}"
        return headers

    def get(self, endpoint):
        return requests.get(f"{self.base_url}/{endpoint}", headers=self._get_headers())

    def post(self, endpoint, data):
        return requests.post(f"{self.base_url}/{endpoint}", json=data, headers=self._get_headers())

    def put(self, endpoint, data):
        return requests.put(f"{self.base_url}/{endpoint}", json=data, headers=self._get_headers())

    def delete(self, endpoint):
        return requests.delete(f"{self.base_url}/{endpoint}", headers=self._get_headers())
