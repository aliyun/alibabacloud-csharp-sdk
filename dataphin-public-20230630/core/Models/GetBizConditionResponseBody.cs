// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetBizConditionResponseBody : TeaModel {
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
        /// <para>The details of the business condition queried. The content is determined by Env and QueryDraft.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetBizConditionResponseBodyData Data { get; set; }
        public class GetBizConditionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The filter condition applied to statistics when met. For composite conditions, refer to the itemized logic tree for relationships.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fct_c21c3ac0af.rpc_amount&gt;0</para>
            /// </summary>
            [NameInMap("AdjunctWordLogic")]
            [Validation(Required=false)]
            public string AdjunctWordLogic { get; set; }

            /// <summary>
            /// <para>The condition logic organized by calculation period. For basic conditions, view the filter expression. For composite conditions, view the parent condition ID and the composite logic tree.</para>
            /// </summary>
            [NameInMap("BizConditionLogics")]
            [Validation(Required=false)]
            public List<GetBizConditionResponseBodyDataBizConditionLogics> BizConditionLogics { get; set; }
            public class GetBizConditionResponseBodyDataBizConditionLogics : TeaModel {
                /// <summary>
                /// <para>The filter condition applied to statistics when met. For composite conditions, refer to the itemized logic tree for relationships.</para>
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
                /// <para>The business condition associated with the current logic. Pass this value as the Id parameter to GetBizCondition when querying conditions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223535</para>
                /// </summary>
                [NameInMap("BizConditionId")]
                [Validation(Required=false)]
                public long? BizConditionId { get; set; }

                /// <summary>
                /// <para>The nested relationship of composite conditions, returned as a JSON string. Parse it first, and then view the referenced conditions and logical relationships by branch.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;relation&quot;:&quot;OR&quot;,&quot;subLogics&quot;:[{&quot;relation&quot;:&quot;EXPRESSION&quot;,&quot;bizConditionName&quot;:&quot;c21c3ac0ax&quot;,&quot;subLogics&quot;:[]},{&quot;relation&quot;:&quot;EXPRESSION&quot;,&quot;bizConditionName&quot;:&quot;c21c3ac0ay&quot;,&quot;subLogics&quot;:[]}]}</para>
                /// </summary>
                [NameInMap("BizConditionLogicTreeJson")]
                [Validation(Required=false)]
                public string BizConditionLogicTreeJson { get; set; }

                /// <summary>
                /// <para>Distinguishes multiple calculation logics of the same object. This cannot be used as the ID of the object itself.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223536</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The list of business condition IDs directly referenced by the calculation logic. You can query each item by using GetBizCondition.</para>
                /// </summary>
                [NameInMap("LogicSourceIds")]
                [Validation(Required=false)]
                public List<long?> LogicSourceIds { get; set; }

                /// <summary>
                /// <para>Select GetDimTable or GetFactTable based on ModelType and pass this value as ModelId. Composite logic may not have a single source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The name of the source table used by the current calculation logic. Combine with ModelProjectId for cross-project positioning.</para>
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
                /// <para>DIM indicates a dimension table, and DWD indicates a fact table. Used to select the source details API operation.</para>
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
                /// <para>1 indicates day, 2 indicates hour, and 3 indicates minute. Select the corresponding calculation logic based on the period.</para>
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
            /// <para>0 indicates a basic business condition, and 2 indicates a composite business condition. In legacy data, 1 indicates a derived business condition.</para>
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
            public GetBizConditionResponseBodyDataBizEntity BizEntity { get; set; }
            public class GetBizConditionResponseBodyDataBizEntity : TeaModel {
                /// <summary>
                /// <para>The flow instance identity associated after entering the approval flow. This can be empty if no approval is initiated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>901</para>
                /// </summary>
                [NameInMap("ApprovalProcessId")]
                [Validation(Required=false)]
                public string ApprovalProcessId { get; set; }

                /// <summary>
                /// <para>Returned when an approval record exists. Valid values: INIT: Initial. APPROVING: Approving. AGREE: Approved. REJECT: Rejected. FAILED: Failed. REVOKE: Revoked.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INIT</para>
                /// </summary>
                [NameInMap("ApprovalStatus")]
                [Validation(Required=false)]
                public string ApprovalStatus { get; set; }

                /// <summary>
                /// <para>The identifier of the user responsible for the business caliber.</para>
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
                /// <para>The identifier of the business unit to which it belongs. This can be used to limit the list query scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>Used to display the business entity in the UI. For the English name, see Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>支付事件</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>Used to identify the data domain to which it belongs. This is used separately from the business unit ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>214510</para>
                /// </summary>
                [NameInMap("DataDomainId")]
                [Validation(Required=false)]
                public long? DataDomainId { get; set; }

                /// <summary>
                /// <para>The identifier of the user responsible for data management.</para>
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
                /// <para>Records the business meaning or usage instructions of the business entity. This can be empty if not filled in.</para>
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
                /// <para>The identifier of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The English name of the business entity. To display the Chinese name, use Cn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aof</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The online status. Valid values: SUBMITTED: Submitted. APPROVING: Under approval. PUBLISHED: Online. REJECT: Rejected.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PUBLISHED</para>
                /// </summary>
                [NameInMap("OnlineStatus")]
                [Validation(Required=false)]
                public string OnlineStatus { get; set; }

                /// <summary>
                /// <para>The user identifier of the owner responsible for daily O&amp;M.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for the record. To identify the user, use OpsOwner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user identifier of the current owner. This may differ from the creator after a personnel change.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for the record. To identify the user, use Owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The status of the business entity. Valid values: 0: Draft. 1: Submitting. 2: Submitted. 100: Developing. 200: Publishing. 201: Published. For the online status, refer to OnlineStatus.</para>
                /// 
                /// <b>Example:</b>
                /// <para>201</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The subdivided type of the entity. Business objects include NORMAL, ENUM, VIRTUAL, and HIERARCHY. Business activities include BIZ_EVENT, BIZ_SNAPSHOT, and BIZ_PROCESS.</para>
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
                /// <para>The type of the business entity. BIZ_OBJECT indicates a business object, and BIZ_PROCESS indicates a business activity. For specific subtypes, refer to SubdividedType.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIZ_PROCESS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The identifier of the associated business object or business activity. For the entity type, refer to BizEntity.Type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizEntityId")]
            [Validation(Required=false)]
            public long? BizEntityId { get; set; }

            /// <summary>
            /// <para>The entity classification code in legacy records. This field may be empty. To distinguish between business objects and business activities, use BizEntity.Type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BizEntityType")]
            [Validation(Required=false)]
            public long? BizEntityType { get; set; }

            /// <summary>
            /// <para>The identifier of the user responsible for the business caliber.</para>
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
            /// <para>The Chinese name of the business unit for display purposes. To query, use BizUnitId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Transaction</para>
            /// </summary>
            [NameInMap("BizUnitCn")]
            [Validation(Required=false)]
            public string BizUnitCn { get; set; }

            /// <summary>
            /// <para>The identifier of the business unit to which it belongs. This can be used to limit the list query scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7306990012783552</para>
            /// </summary>
            [NameInMap("BizUnitId")]
            [Validation(Required=false)]
            public long? BizUnitId { get; set; }

            /// <summary>
            /// <para>The Chinese name of the business qualifier for display in the console. For the corresponding English name, refer to Name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Valid payment</para>
            /// </summary>
            [NameInMap("Cn")]
            [Validation(Required=false)]
            public string Cn { get; set; }

            /// <summary>
            /// <para>The information about the data domain to which the entity belongs, including the identifier and name of the current level and the identifier of the parent data domain. This can be used to determine business ownership.</para>
            /// </summary>
            [NameInMap("DataDomain")]
            [Validation(Required=false)]
            public GetBizConditionResponseBodyDataDataDomain DataDomain { get; set; }
            public class GetBizConditionResponseBodyDataDataDomain : TeaModel {
                /// <summary>
                /// <para>The English abbreviation configured for the data domain. This can be used to identify the data domain part in a name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trd</para>
                /// </summary>
                [NameInMap("Abbreviation")]
                [Validation(Required=false)]
                public string Abbreviation { get; set; }

                /// <summary>
                /// <para>The identifier of the user responsible for the business caliber.</para>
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
                /// <para>The identifier of the business unit to which it belongs. This can be used to limit the list query scope.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the data domain for display in the console. For the corresponding English name, refer to Name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The identifier of the user responsible for data management.</para>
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
                /// <para>The identifier of the user who last modified this record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The English name of the data domain. To display the Chinese name, use Cn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0a</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user identifier of the owner responsible for daily O&amp;M.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The display name of the O&amp;M owner for the record. To identify the user, use OpsOwner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The user identifier of the current owner. This may differ from the creator after a personnel change.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The display name of the owner for the record. To identify the user, use Owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the direct parent data domain in the data domain hierarchy. Top-level domains may not have a parent.</para>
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
            /// <para>The identifier of the user responsible for data management.</para>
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
            /// <para>The description of the business condition, which records its business meaning or usage instructions. This field can be left empty.</para>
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
            /// <para>The object ID used to query the details of the business condition. Pass this value to the Id parameter of GetBizCondition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223535</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The identifier of the user who last modified this record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("LastModifier")]
            [Validation(Required=false)]
            public string LastModifier { get; set; }

            /// <summary>
            /// <para>The display name of the last modifier for this record. Use LastModifier to identify the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("LastModifierName")]
            [Validation(Required=false)]
            public string LastModifierName { get; set; }

            /// <summary>
            /// <para>Specifies whether compute logic is configured. If the value is true, view the itemized logic by period. If the value is false, homogeneous queries may not have available groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LogicSwitch")]
            [Validation(Required=false)]
            public bool? LogicSwitch { get; set; }

            /// <summary>
            /// <para>Select GetDimTable or GetFactTable based on ModelType and pass this value as ModelId. Composite logic may not have a single source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223390</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public long? ModelId { get; set; }

            /// <summary>
            /// <para>DIM indicates a dimension table, and DWD indicates a fact table. Used to select the source details API operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DWD</para>
            /// </summary>
            [NameInMap("ModelType")]
            [Validation(Required=false)]
            public string ModelType { get; set; }

            /// <summary>
            /// <para>The English name of the business condition. To display the Chinese name, read the Cn field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0ay</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The user identifier of the owner responsible for daily O&amp;M.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10004</para>
            /// </summary>
            [NameInMap("OpsOwner")]
            [Validation(Required=false)]
            public string OpsOwner { get; set; }

            /// <summary>
            /// <para>The display name of the O&amp;M owner for the record. To identify the user, use OpsOwner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample user</para>
            /// </summary>
            [NameInMap("OpsOwnerName")]
            [Validation(Required=false)]
            public string OpsOwnerName { get; set; }

            /// <summary>
            /// <para>The user identifier of the current owner. This may differ from the creator after a personnel change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The display name of the owner for the record. To identify the user, use Owner.</para>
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
            /// <para>The English name of the project to which the object belongs. Use the corresponding project ID when calling the detail operation.</para>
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
            /// <para>The development status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Draft.</description></item>
            /// <item><description>1: Submitting.</description></item>
            /// <item><description>2: Submitted.</description></item>
            /// <item><description>100: Developing.
            /// Objects submitted in the development environment must be separately published to the production environment.</description></item>
            /// </list>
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
            /// <para>The list of attributes referenced in the compute expression. This is used to verify logical attribute dependencies.</para>
            /// </summary>
            [NameInMap("UsedAttributes")]
            [Validation(Required=false)]
            public List<string> UsedAttributes { get; set; }

            /// <summary>
            /// <para>The list of field names referenced in the compute expression. The field names may include the source table prefix, such as fct_c21c3ac0af.rpc_amount.</para>
            /// </summary>
            [NameInMap("UsedFields")]
            [Validation(Required=false)]
            public List<string> UsedFields { get; set; }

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
