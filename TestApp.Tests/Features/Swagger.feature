Feature: Swagger endpoints
  As a developer
  I want to view the embedded OpenAPI spec for the ApiHost service
  So that the Swagger UI can render it in Development

Scenario: Swagger UI config references the configured OpenAPI spec route
  When I send a GET request to "/swagger/index.js"
  Then the response status code should be 200
  And the response body should contain "/swagger/ApiHost.yaml"

Scenario: Embedded OpenAPI spec is served at the configured route
  When I send a GET request to the configured OpenAPI spec route
  Then the response status code should be 200
  And the response body should contain "title: ApiHost"
