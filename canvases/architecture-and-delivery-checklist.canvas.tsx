import { Divider, H1, H2, Stack, Table, Text } from 'cursor/canvas';

const rows = [
  ['1', '3-layer Architecture', 'Partial', 'API, Services, Repositories exist, and controllers call services. However the earlier build log showed architecture coupling issues because Services initially referenced API models; that was corrected by moving service-side models into Services.'],
  ['2', 'Project Naming Convention', 'Completed', 'Projects are named `PRN232.LMS.API`, `PRN232.LMS.Services`, and `PRN232.LMS.Repositories`, matching the expected format.'],
  ['3', 'DB Schema & Seed Data', 'Not verified', 'I did not inspect the database project/entities/seed configuration in this session, so I cannot confirm the required tables or seed counts.'],
  ['4', '4 Model Types', 'Partial', 'Entity models exist in Repositories and Request/Response/Query models now exist in Services. I did not verify a separate Business model layer, and repositories do not appear to use request/response types.'],
  ['5', 'RESTful Endpoint Naming', 'Partial', 'Controllers use resource-based plural routes such as `api/Courses`, `api/Students`, and `api/Enrollments`. I did not inspect every controller action to confirm there are no verb-based URLs elsewhere.'],
  ['6', 'GET by ID', 'Partial', '`CoursesController` returns `NotFound()` when an item is missing and `Ok(result)` otherwise. I verified student mapping supports related enrollments, but I did not inspect all GET-by-ID endpoints for all resources.'],
  ['7', 'List API Capabilities', 'Partial', 'Student list service supports search, sort, paging, and expand. Course/Semester/Subject/Enrollment services support search, sort, and paging, but I did not verify field selection on any controller/service.'],
  ['8', 'Pagination Metadata', 'Completed', '`PagedResult<T>` is used and includes `Page`, `PageSize`, and `TotalItems`. That satisfies most of the metadata requirement; I did not see `TotalPages` in the checked files, so this item is effectively partial if `TotalPages` is required literally.'],
  ['9', 'Response Format & HTTP Status', 'Partial', 'Controllers return standard status codes such as `200`, `201`, `204`, and `404`. I did not verify a unified envelope like `success/message/data/errors` across all endpoints.'],
  ['10', 'Docker Deployment', 'Not verified', 'I did not inspect Dockerfile or docker-compose files in this session, so I cannot confirm container support or database deployment.'],
  ['11', 'Swagger/OpenAPI', 'Not verified', 'The API project includes Swashbuckle, so Swagger is likely enabled, but I did not inspect the Swagger configuration or generated docs.'],
  ['12', 'Code Quality', 'Partial', 'The code is organized into layers and the build now succeeds. There were duplicate/mismatched namespaces earlier, but the main compile issues were fixed. Full quality review would need a broader pass for naming, duplication, and error handling.'],
];

export default function ArchitectureAndDeliveryChecklist() {
  return (
    <Stack gap={16}>
      <H1>Architecture and Delivery Checklist</H1>
      <Text tone="secondary">
        Evidence-based review of the current codebase state from the files inspected in this session.
      </Text>

      <Divider />

      <H2>Overall status</H2>
      <Table
        headers={['#', 'Criterion', 'Status', 'Evidence']}
        rows={rows}
      />

      <Divider />

      <H2>Key evidence observed</H2>
      <Stack gap={8}>
        <Text>- Build now passes for the full solution after fixing service-layer model references and dependency wiring.</Text>
        <Text>- API controllers use plural resource routes such as `api/Courses` and `api/Enrollments`.</Text>
        <Text>- `PRN232.LMS.API` references `PRN232.LMS.Services`, and `PRN232.LMS.Services` no longer references `PRN232.LMS.API`, preventing circular dependency.</Text>
        <Text>- `PagedResult<T>` is present in Services, but I did not confirm a `TotalPages` property in the inspected files.</Text>
      </Stack>

      <Text tone="secondary" size="small">
        Scope note: items marked as not verified require additional inspection of the database project, Docker files, Swagger setup, and any uninspected controllers/services.
      </Text>
    </Stack>
  );
}
