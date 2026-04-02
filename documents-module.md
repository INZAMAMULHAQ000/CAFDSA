Implement Documents module for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Allow file attachments for each WorkOrder.

---------------------------------------
PHASE 1: ENTITY
---------------------------------------

Create:

WorkOrderDocument

Fields:

- Id (int, PK)
- WorkOrderId (int, FK)
- FileName (string)
- FilePath (string)
- FileType (string)
- UploadedByUserId (int, FK)
- UploadedDate (DateTime)

---------------------------------------
PHASE 2: RELATIONSHIPS
---------------------------------------

- WorkOrder → Many Documents
- UserAccount → Many Documents

OnDelete: Restrict

---------------------------------------
PHASE 3: STORAGE
---------------------------------------

Store files in:

/wwwroot/uploads/workorders/

Save only file path in database.

---------------------------------------
PHASE 4: UI (DOCUMENTS TAB)
---------------------------------------

TABLE:

Columns:
- File Name
- Type
- Uploaded By
- Uploaded Date

---------------------------------------
PHASE 5: UPLOAD FEATURE
---------------------------------------

Button: "Upload Document"

Allow:
- PDF
- JPG / PNG
- DOCX (optional)

On upload:
- Save file to server
- Save record in DB

---------------------------------------
PHASE 6: ACTIONS
---------------------------------------

- View (open file)
- Download
- Delete (Admin only)

---------------------------------------
PHASE 7: SECURITY
---------------------------------------

Admin:
    Full control

Resource:
    - Upload allowed
    - View allowed
    - Delete NOT allowed

---------------------------------------
VALIDATION
---------------------------------------

- Max file size (e.g. 10MB)
- Allowed extensions only

---------------------------------------
EXPECTED RESULT
---------------------------------------

- WorkOrders support attachments
- Files properly stored and linked
- Real-world usability achieved