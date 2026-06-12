Feature: Info endpoint
  As a client of the ApiHost
  I want to query the info endpoint
  So that I can retrieve service configuration

Scenario: Info endpoint returns configured app settings
  Given the application is configured with name "MyTestApp", environment "Staging" and worker count 7
  When I send a GET request to "/info"
  Then the response status code should be 200
  And the response body should be JSON with property "applicationName" equal to "MyTestApp"
  And the response body should be JSON with property "environment" equal to "Staging"
  And the response body should be JSON with numeric property "workerCount" equal to 7
