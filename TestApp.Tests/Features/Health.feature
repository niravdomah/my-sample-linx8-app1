Feature: Health endpoint
  As a client of the ApiHost
  I want to query the health endpoint
  So that I can verify the service is running

Scenario: Health endpoint reports healthy
  When I send a GET request to "/health"
  Then the response status code should be 200
  And the response body should be JSON with property "status" equal to "Healthy"
