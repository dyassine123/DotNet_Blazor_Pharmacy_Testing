import pytest
from utils.api_client import ApiClient

class TestApiMedications:
    
    @pytest.fixture(scope="class")
    def api(self):
        client = ApiClient()
        # Login to get token
        client.login("admin@local.com", "Admin123!")
        return client

    def test_get_all_medications(self, api):
        response = api.get("api/medications")
        assert response.status_code == 200
        assert isinstance(response.json(), list)

    def test_create_medication_api(self, api):
        payload = {
            "nom": "API Test Med",
            "nomGenerique": "ApiCillin",
            "fabricant": "PythonPharma",
            "dateExpiration": "2026-12-31T00:00:00",
            "forme": "Tablet",
            "dosage": "500mg",
            "stock": 100,
            "unitéDosage": "mg",
            "description": "Test med from API",
            "classeTherapeutique": "Antibiotic"
        }
        
        # Create
        response = api.post("api/medications", payload)
        assert response.status_code == 201
        data = response.json()
        med_id = data["medicationId"]
        
        # Verify Get By ID
        get_response = api.get(f"api/medications/{med_id}")
        assert get_response.status_code == 200
        assert get_response.json()["nom"] == "API Test Med"
        
        # Cleanup (Delete)
        del_response = api.delete(f"api/medications/{med_id}")
        assert del_response.status_code == 204
