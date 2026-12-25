// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListAtomicIndexResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. A value of OK indicates that the request is normal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated results of atomic metrics. The record list is in Data.Data, and the total count is in Data.TotalCount.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListAtomicIndexResponseBodyData Data { get; set; }
        public class ListAtomicIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The atomic metric records on the current page. The Id of each item can be used to query details. The last page may contain fewer records than the PageSize value.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListAtomicIndexResponseBodyDataData> Data { get; set; }
            public class ListAtomicIndexResponseBodyDataData : TeaModel {
                /// <summary>
                /// <para>The flow instance identity associated after entering the approval flow. This parameter can be empty if no approval is initiated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>901</para>
                /// </summary>
                [NameInMap("ApprovalProcessId")]
                [Validation(Required=false)]
                public long? ApprovalProcessId { get; set; }

                /// <summary>
                /// <para>Returned when an approval record exists. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>INIT: Initial.</description></item>
                /// <item><description>APPROVING: Approving.</description></item>
                /// <item><description>AGREE: Approved.</description></item>
                /// <item><description>REJECT: Rejected.</description></item>
                /// <item><description>FAILED: Failed.</description></item>
                /// <item><description>REVOKE: Revoked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>INIT</para>
                /// </summary>
                [NameInMap("ApprovalStatus")]
                [Validation(Required=false)]
                public string ApprovalStatus { get; set; }

                /// <summary>
                /// <para>Describes the aggregation or derivation calculation method. If multiple calculation logics exist, refer to the items in AtomicIndexLogics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>COUNT(fct_c21c3ac0af.rpc_amount)</para>
                /// </summary>
                [NameInMap("AtomIndexLogic")]
                [Validation(Required=false)]
                public string AtomIndexLogic { get; set; }

                /// <summary>
                /// <para>The type of the atomic metric. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PROTO: Common atomic metric.</description></item>
                /// <item><description>DERIVED: Derived atomic metric.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PROTO</para>
                /// </summary>
                [NameInMap("AtomIndexType")]
                [Validation(Required=false)]
                public string AtomIndexType { get; set; }

                /// <summary>
                /// <para>The calculation logics of the atomic metric for each period. Select the corresponding item based on PeriodType. For common metrics, view the source table. For derived atomic metrics, view the referenced parent metrics.</para>
                /// </summary>
                [NameInMap("AtomicIndexLogics")]
                [Validation(Required=false)]
                public List<ListAtomicIndexResponseBodyDataDataAtomicIndexLogics> AtomicIndexLogics { get; set; }
                public class ListAtomicIndexResponseBodyDataDataAtomicIndexLogics : TeaModel {
                    /// <summary>
                    /// <para>The ID of the associated atomic metric. You can pass this value to the Id parameter of GetAtomicIndex.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223528</para>
                    /// </summary>
                    [NameInMap("AtomIndexId")]
                    [Validation(Required=false)]
                    public long? AtomIndexId { get; set; }

                    /// <summary>
                    /// <para>Describes the aggregation or derivation calculation method. If multiple calculation logics exist, refer to the items in AtomicIndexLogics.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>COUNT(fct_c21c3ac0af.rpc_amount)</para>
                    /// </summary>
                    [NameInMap("AtomIndexLogic")]
                    [Validation(Required=false)]
                    public string AtomIndexLogic { get; set; }

                    /// <summary>
                    /// <para>Represents the referenced metric by using the business unit and atomic metric names. This can be used to distinguish references with the same name across different business units.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LD_odps_vvp_dev.c21c3ac0aa / 10</para>
                    /// </summary>
                    [NameInMap("AtomIndexLogicByBizUnitAndName")]
                    [Validation(Required=false)]
                    public string AtomIndexLogicByBizUnitAndName { get; set; }

                    /// <summary>
                    /// <para>Displays the referenced atomic metrics by name to facilitate the understanding of the derivation calculation logic.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aa / 10</para>
                    /// </summary>
                    [NameInMap("AtomIndexLogicByName")]
                    [Validation(Required=false)]
                    public string AtomIndexLogicByName { get; set; }

                    /// <summary>
                    /// <para>The time column configured for the associated business process. This may differ from the time column specified for the metric.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pay_time</para>
                    /// </summary>
                    [NameInMap("BizProcessTimeColumnName")]
                    [Validation(Required=false)]
                    public string BizProcessTimeColumnName { get; set; }

                    /// <summary>
                    /// <para>Distinguishes multiple calculation logics for the same object. This cannot be used as the ID of the object itself.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223530</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>Specifies whether this calculation logic supports accumulation. A value of true indicates that accumulation is supported. A value of false indicates that the calculation results cannot be directly accumulated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsAccSum")]
                    [Validation(Required=false)]
                    public bool? IsAccSum { get; set; }

                    /// <summary>
                    /// <para>The list of atomic metric IDs directly referenced by the calculation logic. You can use GetAtomicIndex to query each item.</para>
                    /// </summary>
                    [NameInMap("LogicSourceIds")]
                    [Validation(Required=false)]
                    public List<long?> LogicSourceIds { get; set; }

                    /// <summary>
                    /// <para>Select GetDimTable or GetFactTable based on ModelType, and pass this value as ModelId. Composite logics may not have a single source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223390</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The name of the source table used by the current calculation logic. When crossing projects, use this in combination with ModelProjectId for positioning.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af</para>
                    /// </summary>
                    [NameInMap("ModelName")]
                    [Validation(Required=false)]
                    public string ModelName { get; set; }

                    /// <summary>
                    /// <para>The project ID used when querying the table referenced by this logic. This may differ from the project to which the metric or restriction belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7308813864180736</para>
                    /// </summary>
                    [NameInMap("ModelProjectId")]
                    [Validation(Required=false)]
                    public long? ModelProjectId { get; set; }

                    /// <summary>
                    /// <para>The type of the source logical table. Used to select the source details API operation. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>DIM: Dimension table.</description></item>
                    /// <item><description>DWD: Fact table.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DWD</para>
                    /// </summary>
                    [NameInMap("ModelType")]
                    [Validation(Required=false)]
                    public string ModelType { get; set; }

                    /// <summary>
                    /// <para>The list of parent atomic metric IDs referenced by this logic. You can call GetAtomicIndex for each item to view the upstream calculation logic.</para>
                    /// </summary>
                    [NameInMap("ParentAtomicIndexIds")]
                    [Validation(Required=false)]
                    public List<long?> ParentAtomicIndexIds { get; set; }

                    /// <summary>
                    /// <para>The calculation period type. Select the corresponding calculation logic based on the period. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>1: Day.</description></item>
                    /// <item><description>2: Hour.</description></item>
                    /// <item><description>3: Minute.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PeriodType")]
                    [Validation(Required=false)]
                    public int? PeriodType { get; set; }

                    /// <summary>
                    /// <para>Identifies the source path and attribute name referenced by the logic. This can be empty if no path is involved.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
                    /// </summary>
                    [NameInMap("SourcePathAttribute")]
                    [Validation(Required=false)]
                    public string SourcePathAttribute { get; set; }

                    /// <summary>
                    /// <para>The time field identifier for the current logic, which corresponds to the attribute ID of the source table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>302</para>
                    /// </summary>
                    [NameInMap("TimeColumn")]
                    [Validation(Required=false)]
                    public long? TimeColumn { get; set; }

                    /// <summary>
                    /// <para>The English name of the source field used by the current logic to divide the statistical time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pay_time</para>
                    /// </summary>
                    [NameInMap("TimeColumnName")]
                    [Validation(Required=false)]
                    public string TimeColumnName { get; set; }

                    /// <summary>
                    /// <para>The format used when interpreting the values of the time field for this logic.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>yyyyMMdd</para>
                    /// </summary>
                    [NameInMap("TimeFormat")]
                    [Validation(Required=false)]
                    public string TimeFormat { get; set; }

                    /// <summary>
                    /// <para>The list of attributes referenced by the calculation expression. This is used to verify the logical attribute dependencies.</para>
                    /// </summary>
                    [NameInMap("UsedAttributes")]
                    [Validation(Required=false)]
                    public List<string> UsedAttributes { get; set; }

                    /// <summary>
                    /// <para>The list of field names referenced by the calculation expression. The field names may include the source table prefix, such as fct_c21c3ac0af.rpc_amount.</para>
                    /// </summary>
                    [NameInMap("UsedFields")]
                    [Validation(Required=false)]
                    public List<string> UsedFields { get; set; }

                }

                /// <summary>
                /// <para>The information about the associated business entity. Type distinguishes between business objects and business processes, and SubdividedType provides the subdivided type.</para>
                /// </summary>
                [NameInMap("BizEntity")]
                [Validation(Required=false)]
                public ListAtomicIndexResponseBodyDataDataBizEntity BizEntity { get; set; }
                public class ListAtomicIndexResponseBodyDataDataBizEntity : TeaModel {
                    /// <summary>
                    /// <para>The flow instance identity associated after entering the approval flow. This parameter can be empty if no approval is initiated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>901</para>
                    /// </summary>
                    [NameInMap("ApprovalProcessId")]
                    [Validation(Required=false)]
                    public string ApprovalProcessId { get; set; }

                    /// <summary>
                    /// <para>Returned when an approval record exists. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>INIT: Initial.</description></item>
                    /// <item><description>APPROVING: Approving.</description></item>
                    /// <item><description>AGREE: Approved.</description></item>
                    /// <item><description>REJECT: Rejected.</description></item>
                    /// <item><description>FAILED: Failed.</description></item>
                    /// <item><description>REVOKE: Revoked.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>INIT</para>
                    /// </summary>
                    [NameInMap("ApprovalStatus")]
                    [Validation(Required=false)]
                    public string ApprovalStatus { get; set; }

                    /// <summary>
                    /// <para>The user ID of the business owner responsible for the business logic.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10002</para>
                    /// </summary>
                    [NameInMap("BizOwner")]
                    [Validation(Required=false)]
                    public string BizOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("BizOwnerName")]
                    [Validation(Required=false)]
                    public string BizOwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the business unit to which the entity belongs. This can be used to restrict the list query scope.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the business entity displayed in the console. For the English name, see Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>支付事件</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The ID of the data domain to which the entity belongs. This field is used separately from the business unit ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>214510</para>
                    /// </summary>
                    [NameInMap("DataDomainId")]
                    [Validation(Required=false)]
                    public long? DataDomainId { get; set; }

                    /// <summary>
                    /// <para>The user ID of the data owner responsible for data management.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10003</para>
                    /// </summary>
                    [NameInMap("DataOwner")]
                    [Validation(Required=false)]
                    public string DataOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("DataOwnerName")]
                    [Validation(Required=false)]
                    public string DataOwnerName { get; set; }

                    /// <summary>
                    /// <para>The business meaning or usage instructions of the business entity. This field can be empty if not specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Payment event description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:00:00</para>
                    /// </summary>
                    [NameInMap("GmtCreate")]
                    [Validation(Required=false)]
                    public string GmtCreate { get; set; }

                    /// <summary>
                    /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:15:00</para>
                    /// </summary>
                    [NameInMap("GmtModified")]
                    [Validation(Required=false)]
                    public string GmtModified { get; set; }

                    /// <summary>
                    /// <para>The unique identifier of the business entity within its scope.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223386</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the user who last modified this record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The display name of the user who last modified this record. Use LastModifier to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name of the business entity. To display the Chinese name, read the Cn field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aof</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>SUBMITTED: Submitted.</description></item>
                    /// <item><description>APPROVING: Under approval.</description></item>
                    /// <item><description>PUBLISHED: Published.</description></item>
                    /// <item><description>REJECT: Rejected.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PUBLISHED</para>
                    /// </summary>
                    [NameInMap("OnlineStatus")]
                    [Validation(Required=false)]
                    public string OnlineStatus { get; set; }

                    /// <summary>
                    /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>0: Draft.</description></item>
                    /// <item><description>1: Submitting.</description></item>
                    /// <item><description>2: Submitted.</description></item>
                    /// <item><description>100: Developing.</description></item>
                    /// <item><description>200: Publishing.</description></item>
                    /// <item><description>201: Published.
                    /// For the online status, refer to OnlineStatus.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>201</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public int? Status { get; set; }

                    /// <summary>
                    /// <para>Valid values for business objects:</para>
                    /// <list type="bullet">
                    /// <item><description>NORMAL: Normal.</description></item>
                    /// <item><description>ENUM: Enumeration.</description></item>
                    /// <item><description>VIRTUAL: Virtual.</description></item>
                    /// <item><description>HIERARCHY: Hierarchy.
                    /// Valid values for business activities:</description></item>
                    /// <item><description>BIZ_EVENT: Event.</description></item>
                    /// <item><description>BIZ_SNAPSHOT: Snapshot.</description></item>
                    /// <item><description>BIZ_PROCESS: Process.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIZ_EVENT</para>
                    /// </summary>
                    [NameInMap("SubdividedType")]
                    [Validation(Required=false)]
                    public string SubdividedType { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>BIZ_OBJECT: Business object.</description></item>
                    /// <item><description>BIZ_PROCESS: Business activity.
                    /// For specific subtypes, refer to SubdividedType.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIZ_PROCESS</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The identifier of the associated business object or business activity. For entity categories, refer to BizEntity.Type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("BizEntityId")]
                [Validation(Required=false)]
                public long? BizEntityId { get; set; }

                /// <summary>
                /// <para>The user ID of the business owner responsible for the business logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the business unit used for display purposes. Use BizUnitId for queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction</para>
                /// </summary>
                [NameInMap("BizUnitCn")]
                [Validation(Required=false)]
                public string BizUnitCn { get; set; }

                /// <summary>
                /// <para>The ID of the business unit to which the entity belongs. This can be used to restrict the list query scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The English name of the business unit to which the object belongs. This may differ from the project name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade</para>
                /// </summary>
                [NameInMap("BizUnitName")]
                [Validation(Required=false)]
                public string BizUnitName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the atomic metric used for UI display. For the corresponding English name, refer to Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Number of payments</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The information about the data domain to which the entity belongs, including the ID and name of the current level and the ID of the parent data domain. This can be used to determine business ownership.</para>
                /// </summary>
                [NameInMap("DataDomain")]
                [Validation(Required=false)]
                public ListAtomicIndexResponseBodyDataDataDataDomain DataDomain { get; set; }
                public class ListAtomicIndexResponseBodyDataDataDataDomain : TeaModel {
                    /// <summary>
                    /// <para>The English abbreviation configured for the data domain. This can be used to identify the data domain part in naming.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>trd</para>
                    /// </summary>
                    [NameInMap("Abbreviation")]
                    [Validation(Required=false)]
                    public string Abbreviation { get; set; }

                    /// <summary>
                    /// <para>The user ID of the business owner responsible for the business logic.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10002</para>
                    /// </summary>
                    [NameInMap("BizOwner")]
                    [Validation(Required=false)]
                    public string BizOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the business owner for this record. Use BizOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("BizOwnerName")]
                    [Validation(Required=false)]
                    public string BizOwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the business unit to which the entity belongs. This can be used to restrict the list query scope.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the data domain used for UI display. For the corresponding English name, refer to Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user ID of the data owner responsible for data management.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10003</para>
                    /// </summary>
                    [NameInMap("DataOwner")]
                    [Validation(Required=false)]
                    public string DataOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("DataOwnerName")]
                    [Validation(Required=false)]
                    public string DataOwnerName { get; set; }

                    /// <summary>
                    /// <para>The business meaning or usage instructions of the data domain. This field can be empty if not specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The Chinese path that includes the names of parent data domains.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction/Payment</para>
                    /// </summary>
                    [NameInMap("FullCn")]
                    [Validation(Required=false)]
                    public string FullCn { get; set; }

                    /// <summary>
                    /// <para>The English path that includes the names of parent data domains.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>trade/payment</para>
                    /// </summary>
                    [NameInMap("FullName")]
                    [Validation(Required=false)]
                    public string FullName { get; set; }

                    /// <summary>
                    /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:00:00</para>
                    /// </summary>
                    [NameInMap("GmtCreate")]
                    [Validation(Required=false)]
                    public string GmtCreate { get; set; }

                    /// <summary>
                    /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:15:00</para>
                    /// </summary>
                    [NameInMap("GmtModified")]
                    [Validation(Required=false)]
                    public string GmtModified { get; set; }

                    /// <summary>
                    /// <para>The unique identifier of the data domain within its scope.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>214510</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the user who last modified this record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The display name of the user who last modified this record. Use LastModifier to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name that identifies the data domain. To display the Chinese name, read the Cn field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0a</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the direct parent used to build the data domain hierarchy. Top-level domains may not have a parent.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>102</para>
                    /// </summary>
                    [NameInMap("ParentDataDomainId")]
                    [Validation(Required=false)]
                    public long? ParentDataDomainId { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which this record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The user ID of the data owner responsible for data management.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The display name of the data owner for this record. Use DataOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The data type of the calculation result, such as BIGINT, DOUBLE, or STRING. The specific type is determined by the metric definition and the computing engine.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The business meaning or usage instructions of the atomic metric. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Description of payment count</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The time when the record was first created. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The time when the record was last updated. The format is yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The object ID used to query the details of the atomic metric. Pass this value to the Id parameter of GetAtomicIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether this calculation logic supports accumulation. A value of true indicates that accumulation is supported. A value of false indicates that the calculation results cannot be directly accumulated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsAccSum")]
                [Validation(Required=false)]
                public bool? IsAccSum { get; set; }

                /// <summary>
                /// <para>The ID of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the user who last modified this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>Specifies whether calculation logic is configured. If the value is true, view the itemized logic by period. If the value is false, queries from the same source may not have available groups.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("LogicSwitch")]
                [Validation(Required=false)]
                public bool? LogicSwitch { get; set; }

                /// <summary>
                /// <para>Select GetDimTable or GetFactTable based on ModelType, and pass this value as ModelId. Composite logics may not have a single source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The type of the source logical table. Used to select the source details API operation. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>DIM: Dimension table.</description></item>
                /// <item><description>DWD: Fact table.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DWD</para>
                /// </summary>
                [NameInMap("ModelType")]
                [Validation(Required=false)]
                public string ModelType { get; set; }

                /// <summary>
                /// <para>The English name that identifies the atomic metric. To display the Chinese name, read the Cn field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aa</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the O&amp;M owner responsible for daily operations and maintenance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for this record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user ID of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for this record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The list of parent atomic metric IDs associated with a derived atomic metric. This field can be empty for regular metrics. For period-based dependencies, refer to AtomicIndexLogics.</para>
                /// </summary>
                [NameInMap("ParentIds")]
                [Validation(Required=false)]
                public List<long?> ParentIds { get; set; }

                /// <summary>
                /// <para>The list of available calculation period types for the metric, such as 1 day, 2 hours, or 3 minutes. The specific logic is distinguished by PeriodType in AtomicIndexLogics.</para>
                /// </summary>
                [NameInMap("PeriodTypes")]
                [Validation(Required=false)]
                public List<int?> PeriodTypes { get; set; }

                /// <summary>
                /// <para>The display name of the project to which the object belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction development project</para>
                /// </summary>
                [NameInMap("ProjectCn")]
                [Validation(Required=false)]
                public string ProjectCn { get; set; }

                /// <summary>
                /// <para>The identifier of the project to which the object belongs. Pass this value together with Env when querying the object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

                /// <summary>
                /// <para>The name of the project to which the object belongs. Use the corresponding project ID when calling the details API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_project</para>
                /// </summary>
                [NameInMap("ProjectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The project to which the source logical table belongs. It is used together with ModelId when querying source tables.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("SourceModelProjectId")]
                [Validation(Required=false)]
                public long? SourceModelProjectId { get; set; }

                /// <summary>
                /// <para>Identifies the source path and attribute name referenced by the logic. This can be empty if no path is involved.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("SourcePathAttribute")]
                [Validation(Required=false)]
                public string SourcePathAttribute { get; set; }

                /// <summary>
                /// <para>The development status. Valid values: 0: Draft. 1: Submitting. 2: Submitted. 100: In development. After a task is submitted in the development environment, it must be separately published to the production environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which this record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The ID of the attribute used as the business time in the source logical table. It corresponds to Id in AttributeList.</para>
                /// 
                /// <b>Example:</b>
                /// <para>302</para>
                /// </summary>
                [NameInMap("TimeColAttributeId")]
                [Validation(Required=false)]
                public long? TimeColAttributeId { get; set; }

                /// <summary>
                /// <para>The date and time format used when reading the business time field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyyMMdd</para>
                /// </summary>
                [NameInMap("TimeColFormat")]
                [Validation(Required=false)]
                public string TimeColFormat { get; set; }

                /// <summary>
                /// <para>The identifier of the measurement unit configured for the metric. It may be empty if no unit is configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8010</para>
                /// </summary>
                [NameInMap("UnitId")]
                [Validation(Required=false)]
                public long? UnitId { get; set; }

                /// <summary>
                /// <para>The display unit used for result values. It may be empty if no unit is configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Yuan</para>
                /// </summary>
                [NameInMap("UnitName")]
                [Validation(Required=false)]
                public string UnitName { get; set; }

                /// <summary>
                /// <para>The default value in the current modeling creation process is 0. For the specific unit, refer to UnitId and UnitName.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("UnitType")]
                [Validation(Required=false)]
                public long? UnitType { get; set; }

                /// <summary>
                /// <para>The list of attributes referenced by the calculation expression. This is used to verify the logical attribute dependencies.</para>
                /// </summary>
                [NameInMap("UsedAttributes")]
                [Validation(Required=false)]
                public List<string> UsedAttributes { get; set; }

                /// <summary>
                /// <para>The list of field names referenced by the calculation expression. The field names may include the source table prefix, such as fct_c21c3ac0af.rpc_amount.</para>
                /// </summary>
                [NameInMap("UsedFields")]
                [Validation(Required=false)]
                public List<string> UsedFields { get; set; }

            }

            /// <summary>
            /// <para>The total number of records that meet the conditions. If DoNotCount is set to true, this value is not used to determine the last page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the backend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
