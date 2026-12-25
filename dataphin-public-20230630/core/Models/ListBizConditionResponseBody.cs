// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListBizConditionResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated results of business conditions. The record list is in Data.Data, and the total count is in Data.TotalCount.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListBizConditionResponseBodyData Data { get; set; }
        public class ListBizConditionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The business condition records on the current page. The Id of each item can be used to query details. The last page may contain fewer records than the PageSize.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListBizConditionResponseBodyDataData> Data { get; set; }
            public class ListBizConditionResponseBodyDataData : TeaModel {
                /// <summary>
                /// <para>The filter condition applied to statistics when met. For composite conditions, refer to the itemized logic tree to view the relationships.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af.rpc_amount&gt;0</para>
                /// </summary>
                [NameInMap("AdjunctWordLogic")]
                [Validation(Required=false)]
                public string AdjunctWordLogic { get; set; }

                /// <summary>
                /// <para>The condition logic organized by computing period. For basic conditions, view the filter expression. For composite conditions, view the parent condition ID and the composite logic tree.</para>
                /// </summary>
                [NameInMap("BizConditionLogics")]
                [Validation(Required=false)]
                public List<ListBizConditionResponseBodyDataDataBizConditionLogics> BizConditionLogics { get; set; }
                public class ListBizConditionResponseBodyDataDataBizConditionLogics : TeaModel {
                    /// <summary>
                    /// <para>The filter condition applied to statistics when met. For composite conditions, refer to the itemized logic tree to view the relationships.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af.rpc_amount&gt;0</para>
                    /// </summary>
                    [NameInMap("AdjunctWordLogic")]
                    [Validation(Required=false)]
                    public string AdjunctWordLogic { get; set; }

                    /// <summary>
                    /// <para>A legacy reserved field. This value is not mapped for the current itemized logic. To query referenced business conditions, use ParentBizConditionIds or LogicSourceIds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>701</para>
                    /// </summary>
                    [NameInMap("AdjunctWordLogicId")]
                    [Validation(Required=false)]
                    public string AdjunctWordLogicId { get; set; }

                    /// <summary>
                    /// <para>The business condition associated with the current logic. Pass this value as the Id parameter to GetBizCondition when querying the condition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223535</para>
                    /// </summary>
                    [NameInMap("BizConditionId")]
                    [Validation(Required=false)]
                    public long? BizConditionId { get; set; }

                    /// <summary>
                    /// <para>The nested relationships of composite conditions, returned as a JSON string. Parse the string first, and then view the referenced conditions and logical relationships by branch.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;relation&quot;:&quot;OR&quot;,&quot;subLogics&quot;:[{&quot;relation&quot;:&quot;EXPRESSION&quot;,&quot;bizConditionName&quot;:&quot;c21c3ac0ax&quot;,&quot;subLogics&quot;:[]},{&quot;relation&quot;:&quot;EXPRESSION&quot;,&quot;bizConditionName&quot;:&quot;c21c3ac0ay&quot;,&quot;subLogics&quot;:[]}]}</para>
                    /// </summary>
                    [NameInMap("BizConditionLogicTreeJson")]
                    [Validation(Required=false)]
                    public string BizConditionLogicTreeJson { get; set; }

                    /// <summary>
                    /// <para>The ID used to distinguish multiple computing logics of the same object. This cannot be used as the ID of the object itself.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223536</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The list of business condition IDs directly referenced by the computing logic. You can query each item by using GetBizCondition.</para>
                    /// </summary>
                    [NameInMap("LogicSourceIds")]
                    [Validation(Required=false)]
                    public List<long?> LogicSourceIds { get; set; }

                    /// <summary>
                    /// <para>Select GetDimTable or GetFactTable based on ModelType, and pass this value as ModelId. Composite logic may not have a single source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223390</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The name of the source table used by the current computing logic. Combine this with ModelProjectId for location across projects.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af</para>
                    /// </summary>
                    [NameInMap("ModelName")]
                    [Validation(Required=false)]
                    public string ModelName { get; set; }

                    /// <summary>
                    /// <para>The ProjectId used when querying the table referenced by this logic. This may differ from the project to which the metric or condition belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7308813864180736</para>
                    /// </summary>
                    [NameInMap("ModelProjectId")]
                    [Validation(Required=false)]
                    public long? ModelProjectId { get; set; }

                    /// <summary>
                    /// <para>The type of the source logical table. DIM indicates a dimension table, and DWD indicates a fact table. This is used to select the source details operation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DWD</para>
                    /// </summary>
                    [NameInMap("ModelType")]
                    [Validation(Required=false)]
                    public string ModelType { get; set; }

                    /// <summary>
                    /// <para>The list of business condition IDs referenced by the composite logic. You can pass each item as the Id parameter to GetBizCondition to query the condition.</para>
                    /// </summary>
                    [NameInMap("ParentBizConditionIds")]
                    [Validation(Required=false)]
                    public List<long?> ParentBizConditionIds { get; set; }

                    /// <summary>
                    /// <para>The computing period type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>1: Day.</description></item>
                    /// <item><description>2: Hour.</description></item>
                    /// <item><description>3: Minute.
                    /// Select the corresponding computing logic based on the period.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PeriodType")]
                    [Validation(Required=false)]
                    public int? PeriodType { get; set; }

                    /// <summary>
                    /// <para>A legacy field. This value is not populated for the current itemized logic. To view overall dependencies, read SourcePathAttribute on the business condition object.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
                    /// </summary>
                    [NameInMap("SourcePathAttribute")]
                    [Validation(Required=false)]
                    public string SourcePathAttribute { get; set; }

                    /// <summary>
                    /// <para>A legacy field. This value is not populated for the current itemized logic. To view overall dependencies, read UsedAttributes on the business condition object.</para>
                    /// </summary>
                    [NameInMap("UsedAttributes")]
                    [Validation(Required=false)]
                    public List<string> UsedAttributes { get; set; }

                    /// <summary>
                    /// <para>A legacy field. This value is not populated for the current itemized logic. To view overall dependencies, read UsedFields on the business condition object.</para>
                    /// </summary>
                    [NameInMap("UsedFields")]
                    [Validation(Required=false)]
                    public List<string> UsedFields { get; set; }

                }

                /// <summary>
                /// <para>The business condition type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Basic business condition.</description></item>
                /// <item><description>2: Composite business condition.
                /// In legacy data, 1 indicates a derived business condition.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("BizConditionType")]
                [Validation(Required=false)]
                public int? BizConditionType { get; set; }

                /// <summary>
                /// <para>The information about the associated business entity. Type distinguishes between business objects and business activities, and SubdividedType provides the subdivided type.</para>
                /// </summary>
                [NameInMap("BizEntity")]
                [Validation(Required=false)]
                public ListBizConditionResponseBodyDataDataBizEntity BizEntity { get; set; }
                public class ListBizConditionResponseBodyDataDataBizEntity : TeaModel {
                    /// <summary>
                    /// <para>The instance identity of the flow associated after entering the approval flow. This can be empty if no approval is initiated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>901</para>
                    /// </summary>
                    [NameInMap("ApprovalProcessId")]
                    [Validation(Required=false)]
                    public string ApprovalProcessId { get; set; }

                    /// <summary>
                    /// <para>The approval status, returned when an approval record exists. Valid values:</para>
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
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The identifier of the business segment to which the entity belongs. This can be used to limit the scope of list queries.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the business entity used for display in the interface. For the corresponding English name, see Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>支付事件</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The identifier of the data domain to which the entity belongs. This is used separately from the business segment ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>214510</para>
                    /// </summary>
                    [NameInMap("DataDomainId")]
                    [Validation(Required=false)]
                    public long? DataDomainId { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The business meaning or usage instructions of the business entity. This can be empty if not filled in.</para>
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
                    /// <para>The user identifier of the user who last modified this record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The display name of the last modifier of the record. Use LastModifier to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name that identifies the business entity. To display the Chinese name, use Cn.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aof</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The online status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>SUBMITTED: Submitted.</description></item>
                    /// <item><description>APPROVING: Under approval.</description></item>
                    /// <item><description>PUBLISHED: Online.</description></item>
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
                    /// <para>The user identifier of the person responsible for daily O&amp;M.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the O&amp;M owner of the record. Use OpsOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The display name of the owner of the record. Use Owner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The status of the business entity. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>0: Draft.</description></item>
                    /// <item><description>1: Submitting.</description></item>
                    /// <item><description>2: Submitted.</description></item>
                    /// <item><description>100: Developing.</description></item>
                    /// <item><description>200: Publishing.</description></item>
                    /// <item><description>201: Published.
                    /// For the online status, see OnlineStatus.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>201</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public int? Status { get; set; }

                    /// <summary>
                    /// <para>The subdivided type of the entity. For business objects, valid values are NORMAL (Normal), ENUM (Enumeration), VIRTUAL (Virtual), and HIERARCHY (Hierarchy). For business activities, valid values are BIZ_EVENT (Event), BIZ_SNAPSHOT (Snapshot), and BIZ_PROCESS (Process).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIZ_EVENT</para>
                    /// </summary>
                    [NameInMap("SubdividedType")]
                    [Validation(Required=false)]
                    public string SubdividedType { get; set; }

                    /// <summary>
                    /// <para>The identifier of the tenant to which the record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>The category of the business entity. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>BIZ_OBJECT: Business object.</description></item>
                    /// <item><description>BIZ_PROCESS: Business activity.
                    /// For specific subtypes, see SubdividedType.</description></item>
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
                /// <para>The identifier of the associated business object or business activity. For the entity category, see BizEntity.Type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("BizEntityId")]
                [Validation(Required=false)]
                public long? BizEntityId { get; set; }

                /// <summary>
                /// <para>The entity category code in legacy records. This field may be empty. To distinguish between business objects and business activities, read BizEntity.Type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BizEntityType")]
                [Validation(Required=false)]
                public long? BizEntityType { get; set; }

                /// <summary>
                /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                /// <para>The Chinese name used to display the business unit to which the entity belongs. Use BizUnitId for queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction</para>
                /// </summary>
                [NameInMap("BizUnitCn")]
                [Validation(Required=false)]
                public string BizUnitCn { get; set; }

                /// <summary>
                /// <para>The identifier of the business segment to which the entity belongs. This can be used to limit the scope of list queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name used to display the business modifier in the interface. For the corresponding English name, see Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Valid payment</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The information about the data domain to which the entity belongs, including the identifier and name of the current level and the identifier of the parent data domain. This can be used to locate the business ownership.</para>
                /// </summary>
                [NameInMap("DataDomain")]
                [Validation(Required=false)]
                public ListBizConditionResponseBodyDataDataDataDomain DataDomain { get; set; }
                public class ListBizConditionResponseBodyDataDataDataDomain : TeaModel {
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
                    /// <para>The user identifier of the business owner responsible for the business definition.</para>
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
                    /// <para>The identifier of the business segment to which the entity belongs. This can be used to limit the scope of list queries.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name used to display the data domain in the interface. For the corresponding English name, see Name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the data owner responsible for data management.</para>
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
                    /// <para>The business meaning or usage instructions of the data domain. This field can be empty if not filled in.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The Chinese path that includes the name of the parent data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction/Payment</para>
                    /// </summary>
                    [NameInMap("FullCn")]
                    [Validation(Required=false)]
                    public string FullCn { get; set; }

                    /// <summary>
                    /// <para>The English path that includes the name of the parent data domain.</para>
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
                    /// <para>The user identifier of the user who last modified this record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The display name of the last modifier of the record. Use LastModifier to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name that identifies the data domain. To display the Chinese name, use Cn.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0a</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the person responsible for daily O&amp;M.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The display name of the O&amp;M owner of the record. Use OpsOwner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The display name of the owner of the record. Use Owner to identify the user.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the direct parent data domain in a data domain hierarchy. Top-level data domains may not have a parent.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>102</para>
                    /// </summary>
                    [NameInMap("ParentDataDomainId")]
                    [Validation(Required=false)]
                    public long? ParentDataDomainId { get; set; }

                    /// <summary>
                    /// <para>The identifier of the tenant to which the record belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The user identifier of the data owner responsible for data management.</para>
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
                /// <para>The business meaning or usage instructions of the business qualifier. This field can be empty if not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Valid payment description</para>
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
                /// <para>The object ID used to query the details of the business qualifier. Pass this value to the Id parameter of GetBizCondition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223535</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The user identifier of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier of the record. Use LastModifier to identify the user.</para>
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
                /// <para>Select GetDimTable or GetFactTable based on ModelType, and pass this value as ModelId. Composite logic may not have a single source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The type of the source logical table. DIM indicates a dimension table, and DWD indicates a fact table. This is used to select the source details operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DWD</para>
                /// </summary>
                [NameInMap("ModelType")]
                [Validation(Required=false)]
                public string ModelType { get; set; }

                /// <summary>
                /// <para>The English name of the business qualifier. To display the Chinese name, read the Cn field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0ay</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user identifier of the person responsible for daily O&amp;M.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner of the record. Use OpsOwner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user identifier of the current owner. This may differ from the creator after personnel changes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner of the record. Use Owner to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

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
                /// <para>The ID of the project to which the object belongs. Pass this value together with Env when querying the object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

                /// <summary>
                /// <para>The English name of the project to which the object belongs. Use the corresponding project ID when calling the details API operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_project</para>
                /// </summary>
                [NameInMap("ProjectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The project to which the source logical table belongs. Use this value together with ModelId when querying the source table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("SourceModelProjectId")]
                [Validation(Required=false)]
                public long? SourceModelProjectId { get; set; }

                /// <summary>
                /// <para>The source path and attribute name of the logical reference. This field can be empty if no path is involved.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af.dim_c21c3ac0an.c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("SourcePathAttribute")]
                [Validation(Required=false)]
                public string SourcePathAttribute { get; set; }

                /// <summary>
                /// <para>The development status. Valid values: 0: Draft, 1: Submitting, 2: Submitted, and 100: Developing. Objects submitted in the development environment must be separately published to the production environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The identifier of the tenant to which the record belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The list of attributes referenced by the calculation expression. This list is used to verify logical attribute dependencies.</para>
                /// </summary>
                [NameInMap("UsedAttributes")]
                [Validation(Required=false)]
                public List<string> UsedAttributes { get; set; }

                /// <summary>
                /// <para>The list of field names referenced by the calculation expression. The field names may contain the source table prefix, such as fct_c21c3ac0af.rpc_amount.</para>
                /// </summary>
                [NameInMap("UsedFields")]
                [Validation(Required=false)]
                public List<string> UsedFields { get; set; }

            }

            /// <summary>
            /// <para>The total number of records that meet the conditions. If DoNotCount is set to true, do not rely on this value to determine the last page.</para>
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
