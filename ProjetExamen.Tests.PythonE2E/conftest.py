import pytest
import os
from selenium import webdriver
from selenium.webdriver.chrome.service import Service as ChromeService
from webdriver_manager.chrome import ChromeDriverManager
from datetime import datetime

@pytest.fixture(scope="session")
def driver_path():
    """Installs ChromeDriver once per session."""
    return ChromeDriverManager().install()

@pytest.fixture(scope="function")
def driver(driver_path, request):
    options = webdriver.ChromeOptions()
    options.add_argument("--disable-gpu")
    options.add_argument("--no-sandbox")
    options.add_argument("--ignore-certificate-errors")
    
    # Use cached path
    service = ChromeService(driver_path)
    driver = webdriver.Chrome(service=service, options=options)
    driver.implicitly_wait(10)
    
    yield driver
    
    # Traceability: Take screenshot on failure or end of test
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    test_name = request.node.name
    
    # Define Traceability Path matching Guideline
    # Relative to this file: ../TestResults/Python
    project_root = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
    trace_dir = os.path.join(project_root, "TestResults", "Python")
    os.makedirs(trace_dir, exist_ok=True)
    
    screenshot_path = os.path.join(trace_dir, f"{test_name}_{timestamp}.png")
    driver.save_screenshot(screenshot_path)
    
    driver.quit()
