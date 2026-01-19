import pytest
from utils.api_client import ApiClient

class TestApiAuth:
    
    def test_login_success(self):
        client = ApiClient()
        success = client.login("admin@local.com", "Admin123!")
        assert success, "Login failed with valid credentials"
        assert client.token is not None, "Token was not retrieved"

    def test_login_failure(self):
        client = ApiClient()
        success = client.login("admin@local.com", "WrongPassword!")
        assert not success, "Login succeeded with invalid credentials"
        assert client.token is None
