// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetFactTableResponseBody : TeaModel {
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
        /// <para>The query result for the fact table details, including the field list, fact table information, and scheduling configuration.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetFactTableResponseBodyData Data { get; set; }
        public class GetFactTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of fields in the fact table.</para>
            /// </summary>
            [NameInMap("AttributeList")]
            [Validation(Required=false)]
            public List<GetFactTableResponseBodyDataAttributeList> AttributeList { get; set; }
            public class GetFactTableResponseBodyDataAttributeList : TeaModel {
                /// <summary>
                /// <para>The data type of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("AttributeDataType")]
                [Validation(Required=false)]
                public string AttributeDataType { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is a partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AttributeIsPartition")]
                [Validation(Required=false)]
                public bool? AttributeIsPartition { get; set; }

                /// <summary>
                /// <para>The calculation logic of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src.id</para>
                /// </summary>
                [NameInMap("AttributeLogic")]
                [Validation(Required=false)]
                public string AttributeLogic { get; set; }

                /// <summary>
                /// <para>The scope of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>public</para>
                /// </summary>
                [NameInMap("AttributeScope")]
                [Validation(Required=false)]
                public string AttributeScope { get; set; }

                /// <summary>
                /// <para>The order of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AttributeSeq")]
                [Validation(Required=false)]
                public int? AttributeSeq { get; set; }

                /// <summary>
                /// <para>The code of the attribute type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AttributeType")]
                [Validation(Required=false)]
                public int? AttributeType { get; set; }

                /// <summary>
                /// <para>The ID of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The name of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the business activity to which the event belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("BizProcessId")]
                [Validation(Required=false)]
                public long? BizProcessId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment number</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The ID of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The name of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The description of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment number description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The list of dimension association information for the field.</para>
                /// </summary>
                [NameInMap("DimRelationDTOList")]
                [Validation(Required=false)]
                public List<GetFactTableResponseBodyDataAttributeListDimRelationDTOList> DimRelationDTOList { get; set; }
                public class GetFactTableResponseBodyDataAttributeListDimRelationDTOList : TeaModel {
                    /// <summary>
                    /// <para>The default value for the association.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-1</para>
                    /// </summary>
                    [NameInMap("AttributeDefaultValue")]
                    [Validation(Required=false)]
                    public string AttributeDefaultValue { get; set; }

                    /// <summary>
                    /// <para>The ID of the logical attribute.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>201</para>
                    /// </summary>
                    [NameInMap("AttributeId")]
                    [Validation(Required=false)]
                    public long? AttributeId { get; set; }

                    /// <summary>
                    /// <para>The ID of the dimension to which it belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("DimId")]
                    [Validation(Required=false)]
                    public long? DimId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether a dependency exists.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("HaveDenepency")]
                    [Validation(Required=false)]
                    public bool? HaveDenepency { get; set; }

                    /// <summary>
                    /// <para>The ID of the referenced business object.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>103</para>
                    /// </summary>
                    [NameInMap("RefBizObjectId")]
                    [Validation(Required=false)]
                    public long? RefBizObjectId { get; set; }

                    /// <summary>
                    /// <para>The ID of the referenced dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("RefDimId")]
                    [Validation(Required=false)]
                    public long? RefDimId { get; set; }

                    /// <summary>
                    /// <para>The associated dimension role.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>buyer</para>
                    /// </summary>
                    [NameInMap("RefDimRole")]
                    [Validation(Required=false)]
                    public string RefDimRole { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the associated dimension role.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Buyer</para>
                    /// </summary>
                    [NameInMap("RefDimRoleCn")]
                    [Validation(Required=false)]
                    public string RefDimRoleCn { get; set; }

                    /// <summary>
                    /// <para>The mapping method for the dimension partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TIME_ALIGN</para>
                    /// </summary>
                    [NameInMap("RefDimensionPartitionMappingType")]
                    [Validation(Required=false)]
                    public string RefDimensionPartitionMappingType { get; set; }

                    /// <summary>
                    /// <para>The handling method for unmatched associations.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("RelationType")]
                    [Validation(Required=false)]
                    public int? RelationType { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which it belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The dimension ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("DimensionId")]
                [Validation(Required=false)]
                public long? DimensionId { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The last modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>Indicates whether a downstream dependency exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("HasChildDependence")]
                [Validation(Required=false)]
                public bool? HasChildDependence { get; set; }

                /// <summary>
                /// <para>Indicates whether online attributes exist.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("HasOnline")]
                [Validation(Required=false)]
                public bool? HasOnline { get; set; }

                /// <summary>
                /// <para>The popularity of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.5</para>
                /// </summary>
                [NameInMap("HotVal")]
                [Validation(Required=false)]
                public float? HotVal { get; set; }

                /// <summary>
                /// <para>The ID of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223391</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is a foreign key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsFk")]
                [Validation(Required=false)]
                public bool? IsFk { get; set; }

                /// <summary>
                /// <para>Indicates whether the field has a non-null constraint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsNotNull")]
                [Validation(Required=false)]
                public bool? IsNotNull { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is a physical field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsPhysical")]
                [Validation(Required=false)]
                public bool? IsPhysical { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is a primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsPk")]
                [Validation(Required=false)]
                public bool? IsPk { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is duplicated with the parent dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsRepeat")]
                [Validation(Required=false)]
                public bool? IsRepeat { get; set; }

                /// <summary>
                /// <para>Indicates whether the field has a unique constraint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsUnique")]
                [Validation(Required=false)]
                public bool? IsUnique { get; set; }

                /// <summary>
                /// <para>The ID of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The name of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The ID of the model to which the field belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The English name of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aof_id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The name of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The name of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The partition sequence.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PartitionSeq")]
                [Validation(Required=false)]
                public int? PartitionSeq { get; set; }

                /// <summary>
                /// <para>The time partition type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PartitionType")]
                [Validation(Required=false)]
                public int? PartitionType { get; set; }

                /// <summary>
                /// <para>Indicates whether the field is a recommended field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Recommend")]
                [Validation(Required=false)]
                public bool? Recommend { get; set; }

                /// <summary>
                /// <para>The remark of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Associated by customer code</para>
                /// </summary>
                [NameInMap("Remark")]
                [Validation(Required=false)]
                public string Remark { get; set; }

                /// <summary>
                /// <para>The validation status of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The name of the source table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s_res_geo</para>
                /// </summary>
                [NameInMap("Table")]
                [Validation(Required=false)]
                public string Table { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which it belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The dimension attribute type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public int? Type { get; set; }

            }

            /// <summary>
            /// <para>The fact table information.</para>
            /// </summary>
            [NameInMap("FactTableDTO")]
            [Validation(Required=false)]
            public GetFactTableResponseBodyDataFactTableDTO FactTableDTO { get; set; }
            public class GetFactTableResponseBodyDataFactTableDTO : TeaModel {
                /// <summary>
                /// <para>Indicates whether a version upgrade is allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AllowRebuild")]
                [Validation(Required=false)]
                public bool? AllowRebuild { get; set; }

                /// <summary>
                /// <para>The business end condition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>status=&quot;DONE&quot;</para>
                /// </summary>
                [NameInMap("BizEndCondition")]
                [Validation(Required=false)]
                public string BizEndCondition { get; set; }

                /// <summary>
                /// <para>The name of the business main table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>payment</para>
                /// </summary>
                [NameInMap("BizMainTable")]
                [Validation(Required=false)]
                public string BizMainTable { get; set; }

                /// <summary>
                /// <para>The filter condition for the business main table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>amount&gt;0</para>
                /// </summary>
                [NameInMap("BizMainTableCondition")]
                [Validation(Required=false)]
                public string BizMainTableCondition { get; set; }

                /// <summary>
                /// <para>The query statement for the main table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT * FROM payment</para>
                /// </summary>
                [NameInMap("BizMainTableLogic")]
                [Validation(Required=false)]
                public string BizMainTableLogic { get; set; }

                /// <summary>
                /// <para>The alias for the main table query.</para>
                /// 
                /// <b>Example:</b>
                /// <para>payment_src</para>
                /// </summary>
                [NameInMap("BizMainTableLogicName")]
                [Validation(Required=false)]
                public string BizMainTableLogicName { get; set; }

                /// <summary>
                /// <para>The type of the business main table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BizMainTableType")]
                [Validation(Required=false)]
                public int? BizMainTableType { get; set; }

                /// <summary>
                /// <para>The ID of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10002</para>
                /// </summary>
                [NameInMap("BizOwner")]
                [Validation(Required=false)]
                public string BizOwner { get; set; }

                /// <summary>
                /// <para>The name of the business owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("BizOwnerName")]
                [Validation(Required=false)]
                public string BizOwnerName { get; set; }

                /// <summary>
                /// <para>The list of business process information associated with the fact table.</para>
                /// </summary>
                [NameInMap("BizProcessDTOS")]
                [Validation(Required=false)]
                public List<GetFactTableResponseBodyDataFactTableDTOBizProcessDTOS> BizProcessDTOS { get; set; }
                public class GetFactTableResponseBodyDataFactTableDTOBizProcessDTOS : TeaModel {
                    /// <summary>
                    /// <para>The ID of the approval process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>901</para>
                    /// </summary>
                    [NameInMap("ApprovalProcessId")]
                    [Validation(Required=false)]
                    public string ApprovalProcessId { get; set; }

                    /// <summary>
                    /// <para>The approval status code.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("ApprovalStatus")]
                    [Validation(Required=false)]
                    public int? ApprovalStatus { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the business unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>交易</para>
                    /// </summary>
                    [NameInMap("BizUnitCn")]
                    [Validation(Required=false)]
                    public string BizUnitCn { get; set; }

                    /// <summary>
                    /// <para>The business unit ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the business process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>支付事件</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The list of business events contained in the business process.</para>
                    /// </summary>
                    [NameInMap("ContainedBizEvents")]
                    [Validation(Required=false)]
                    public List<GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSContainedBizEvents> ContainedBizEvents { get; set; }
                    public class GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSContainedBizEvents : TeaModel {
                        /// <summary>
                        /// <para>The ID of the approval process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>901</para>
                        /// </summary>
                        [NameInMap("ApprovalProcessId")]
                        [Validation(Required=false)]
                        public string ApprovalProcessId { get; set; }

                        /// <summary>
                        /// <para>The approval status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>INIT</para>
                        /// </summary>
                        [NameInMap("ApprovalStatus")]
                        [Validation(Required=false)]
                        public string ApprovalStatus { get; set; }

                        /// <summary>
                        /// <para>The business unit ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7306990012783552</para>
                        /// </summary>
                        [NameInMap("BizUnitId")]
                        [Validation(Required=false)]
                        public long? BizUnitId { get; set; }

                        /// <summary>
                        /// <para>The Chinese name of the contained business event.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>支付</para>
                        /// </summary>
                        [NameInMap("Cn")]
                        [Validation(Required=false)]
                        public string Cn { get; set; }

                        /// <summary>
                        /// <para>The data domain ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>214510</para>
                        /// </summary>
                        [NameInMap("DataDomainId")]
                        [Validation(Required=false)]
                        public long? DataDomainId { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being deleted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Deleting")]
                        [Validation(Required=false)]
                        public bool? Deleting { get; set; }

                        /// <summary>
                        /// <para>The description of the contained business event.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Payment description</para>
                        /// </summary>
                        [NameInMap("Des")]
                        [Validation(Required=false)]
                        public string Des { get; set; }

                        /// <summary>
                        /// <para>The creation time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:00:00</para>
                        /// </summary>
                        [NameInMap("GmtCreate")]
                        [Validation(Required=false)]
                        public string GmtCreate { get; set; }

                        /// <summary>
                        /// <para>The last modification time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:15:00</para>
                        /// </summary>
                        [NameInMap("GmtModified")]
                        [Validation(Required=false)]
                        public string GmtModified { get; set; }

                        /// <summary>
                        /// <para>The ID of the contained business event.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>105</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public long? Id { get; set; }

                        /// <summary>
                        /// <para>The ID of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("LastModifier")]
                        [Validation(Required=false)]
                        public string LastModifier { get; set; }

                        /// <summary>
                        /// <para>The name of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("LastModifierName")]
                        [Validation(Required=false)]
                        public string LastModifierName { get; set; }

                        /// <summary>
                        /// <para>The English name of the contained business event.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>pay</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is going offline.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Offlining")]
                        [Validation(Required=false)]
                        public bool? Offlining { get; set; }

                        /// <summary>
                        /// <para>The online status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PUBLISHED</para>
                        /// </summary>
                        [NameInMap("OnlineStatus")]
                        [Validation(Required=false)]
                        public string OnlineStatus { get; set; }

                        /// <summary>
                        /// <para>The ID of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("Owner")]
                        [Validation(Required=false)]
                        public string Owner { get; set; }

                        /// <summary>
                        /// <para>The name of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("OwnerName")]
                        [Validation(Required=false)]
                        public string OwnerName { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being published.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Publishing")]
                        [Validation(Required=false)]
                        public bool? Publishing { get; set; }

                        /// <summary>
                        /// <para>The status of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>201</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public int? Status { get; set; }

                        /// <summary>
                        /// <para>The subdivision type of the entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_EVENT</para>
                        /// </summary>
                        [NameInMap("SubdividedType")]
                        [Validation(Required=false)]
                        public string SubdividedType { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being submitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Submitting")]
                        [Validation(Required=false)]
                        public bool? Submitting { get; set; }

                        /// <summary>
                        /// <para>The ID of the tenant to which it belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                        /// <summary>
                        /// <para>The category of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_PROCESS</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>The data domain ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>214510</para>
                    /// </summary>
                    [NameInMap("DataDomainId")]
                    [Validation(Required=false)]
                    public long? DataDomainId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the business event is being deleted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Deleting")]
                    [Validation(Required=false)]
                    public bool? Deleting { get; set; }

                    /// <summary>
                    /// <para>The description of the business process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Payment event description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The creation time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:00:00</para>
                    /// </summary>
                    [NameInMap("GmtCreate")]
                    [Validation(Required=false)]
                    public string GmtCreate { get; set; }

                    /// <summary>
                    /// <para>The last modification time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:15:00</para>
                    /// </summary>
                    [NameInMap("GmtModified")]
                    [Validation(Required=false)]
                    public string GmtModified { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the business process has dependents.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("HasDependcy")]
                    [Validation(Required=false)]
                    public bool? HasDependcy { get; set; }

                    /// <summary>
                    /// <para>The ID of the business process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223386</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The name of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name of the business process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aof</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The list of Chinese names of the nodes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[]</para>
                    /// </summary>
                    [NameInMap("NodeCns")]
                    [Validation(Required=false)]
                    public List<string> NodeCns { get; set; }

                    /// <summary>
                    /// <para>The node names.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[]</para>
                    /// </summary>
                    [NameInMap("NodeNames")]
                    [Validation(Required=false)]
                    public List<string> NodeNames { get; set; }

                    /// <summary>
                    /// <para>The list of node IDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[]</para>
                    /// </summary>
                    [NameInMap("Nodes")]
                    [Validation(Required=false)]
                    public List<long?> Nodes { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the business event is going offline.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Offlining")]
                    [Validation(Required=false)]
                    public bool? Offlining { get; set; }

                    /// <summary>
                    /// <para>The online status code.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("OnlineStatus")]
                    [Validation(Required=false)]
                    public int? OnlineStatus { get; set; }

                    /// <summary>
                    /// <para>The ID of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The name of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The list of precursor business processes.</para>
                    /// </summary>
                    [NameInMap("PrecursorBizProcesses")]
                    [Validation(Required=false)]
                    public List<GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSPrecursorBizProcesses> PrecursorBizProcesses { get; set; }
                    public class GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSPrecursorBizProcesses : TeaModel {
                        /// <summary>
                        /// <para>The ID of the approval process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>901</para>
                        /// </summary>
                        [NameInMap("ApprovalProcessId")]
                        [Validation(Required=false)]
                        public string ApprovalProcessId { get; set; }

                        /// <summary>
                        /// <para>The approval status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>INIT</para>
                        /// </summary>
                        [NameInMap("ApprovalStatus")]
                        [Validation(Required=false)]
                        public string ApprovalStatus { get; set; }

                        /// <summary>
                        /// <para>The business unit ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7306990012783552</para>
                        /// </summary>
                        [NameInMap("BizUnitId")]
                        [Validation(Required=false)]
                        public long? BizUnitId { get; set; }

                        /// <summary>
                        /// <para>The Chinese name of the precursor business process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>下单</para>
                        /// </summary>
                        [NameInMap("Cn")]
                        [Validation(Required=false)]
                        public string Cn { get; set; }

                        /// <summary>
                        /// <para>The data domain ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>214510</para>
                        /// </summary>
                        [NameInMap("DataDomainId")]
                        [Validation(Required=false)]
                        public long? DataDomainId { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being deleted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Deleting")]
                        [Validation(Required=false)]
                        public bool? Deleting { get; set; }

                        /// <summary>
                        /// <para>The description of the precursor business process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Order placement description</para>
                        /// </summary>
                        [NameInMap("Des")]
                        [Validation(Required=false)]
                        public string Des { get; set; }

                        /// <summary>
                        /// <para>The creation time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:00:00</para>
                        /// </summary>
                        [NameInMap("GmtCreate")]
                        [Validation(Required=false)]
                        public string GmtCreate { get; set; }

                        /// <summary>
                        /// <para>The last modification time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:15:00</para>
                        /// </summary>
                        [NameInMap("GmtModified")]
                        [Validation(Required=false)]
                        public string GmtModified { get; set; }

                        /// <summary>
                        /// <para>The ID of the precursor business process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>106</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public long? Id { get; set; }

                        /// <summary>
                        /// <para>The ID of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("LastModifier")]
                        [Validation(Required=false)]
                        public string LastModifier { get; set; }

                        /// <summary>
                        /// <para>The name of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("LastModifierName")]
                        [Validation(Required=false)]
                        public string LastModifierName { get; set; }

                        /// <summary>
                        /// <para>The English name of the precursor business process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>order</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is going offline.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Offlining")]
                        [Validation(Required=false)]
                        public bool? Offlining { get; set; }

                        /// <summary>
                        /// <para>The online status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PUBLISHED</para>
                        /// </summary>
                        [NameInMap("OnlineStatus")]
                        [Validation(Required=false)]
                        public string OnlineStatus { get; set; }

                        /// <summary>
                        /// <para>The ID of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("Owner")]
                        [Validation(Required=false)]
                        public string Owner { get; set; }

                        /// <summary>
                        /// <para>The name of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("OwnerName")]
                        [Validation(Required=false)]
                        public string OwnerName { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being published.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Publishing")]
                        [Validation(Required=false)]
                        public bool? Publishing { get; set; }

                        /// <summary>
                        /// <para>The status of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>201</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public int? Status { get; set; }

                        /// <summary>
                        /// <para>The subdivision type of the entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_EVENT</para>
                        /// </summary>
                        [NameInMap("SubdividedType")]
                        [Validation(Required=false)]
                        public string SubdividedType { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being submitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Submitting")]
                        [Validation(Required=false)]
                        public bool? Submitting { get; set; }

                        /// <summary>
                        /// <para>The ID of the tenant to which it belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                        /// <summary>
                        /// <para>The category of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_PROCESS</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>The ID of the associated project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7308813864180736</para>
                    /// </summary>
                    [NameInMap("ProjectId")]
                    [Validation(Required=false)]
                    public long? ProjectId { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the business event is being published.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Publishing")]
                    [Validation(Required=false)]
                    public bool? Publishing { get; set; }

                    /// <summary>
                    /// <para>The number of referenced fact tables.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("RefFactTableCount")]
                    [Validation(Required=false)]
                    public int? RefFactTableCount { get; set; }

                    /// <summary>
                    /// <para>The list of referenced entities for the business process.</para>
                    /// </summary>
                    [NameInMap("RefRelations")]
                    [Validation(Required=false)]
                    public List<GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSRefRelations> RefRelations { get; set; }
                    public class GetFactTableResponseBodyDataFactTableDTOBizProcessDTOSRefRelations : TeaModel {
                        /// <summary>
                        /// <para>The ID of the approval process.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>901</para>
                        /// </summary>
                        [NameInMap("ApprovalProcessId")]
                        [Validation(Required=false)]
                        public string ApprovalProcessId { get; set; }

                        /// <summary>
                        /// <para>The approval status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>INIT</para>
                        /// </summary>
                        [NameInMap("ApprovalStatus")]
                        [Validation(Required=false)]
                        public string ApprovalStatus { get; set; }

                        /// <summary>
                        /// <para>The business unit ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7306990012783552</para>
                        /// </summary>
                        [NameInMap("BizUnitId")]
                        [Validation(Required=false)]
                        public long? BizUnitId { get; set; }

                        /// <summary>
                        /// <para>The Chinese name of the referenced entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>客户</para>
                        /// </summary>
                        [NameInMap("Cn")]
                        [Validation(Required=false)]
                        public string Cn { get; set; }

                        /// <summary>
                        /// <para>The data domain ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>214510</para>
                        /// </summary>
                        [NameInMap("DataDomainId")]
                        [Validation(Required=false)]
                        public long? DataDomainId { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being deleted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Deleting")]
                        [Validation(Required=false)]
                        public bool? Deleting { get; set; }

                        /// <summary>
                        /// <para>The description of the referenced entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Customer description</para>
                        /// </summary>
                        [NameInMap("Des")]
                        [Validation(Required=false)]
                        public string Des { get; set; }

                        /// <summary>
                        /// <para>The creation time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:00:00</para>
                        /// </summary>
                        [NameInMap("GmtCreate")]
                        [Validation(Required=false)]
                        public string GmtCreate { get; set; }

                        /// <summary>
                        /// <para>The last modification time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-18 10:15:00</para>
                        /// </summary>
                        [NameInMap("GmtModified")]
                        [Validation(Required=false)]
                        public string GmtModified { get; set; }

                        /// <summary>
                        /// <para>The ID of the referenced entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>107</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public long? Id { get; set; }

                        /// <summary>
                        /// <para>The ID of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("LastModifier")]
                        [Validation(Required=false)]
                        public string LastModifier { get; set; }

                        /// <summary>
                        /// <para>The name of the last modifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("LastModifierName")]
                        [Validation(Required=false)]
                        public string LastModifierName { get; set; }

                        /// <summary>
                        /// <para>The English name of the referenced entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>customer</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is going offline.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Offlining")]
                        [Validation(Required=false)]
                        public bool? Offlining { get; set; }

                        /// <summary>
                        /// <para>The online status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PUBLISHED</para>
                        /// </summary>
                        [NameInMap("OnlineStatus")]
                        [Validation(Required=false)]
                        public string OnlineStatus { get; set; }

                        /// <summary>
                        /// <para>The ID of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("Owner")]
                        [Validation(Required=false)]
                        public string Owner { get; set; }

                        /// <summary>
                        /// <para>The name of the owner.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample user</para>
                        /// </summary>
                        [NameInMap("OwnerName")]
                        [Validation(Required=false)]
                        public string OwnerName { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being published.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Publishing")]
                        [Validation(Required=false)]
                        public bool? Publishing { get; set; }

                        /// <summary>
                        /// <para>The status of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>201</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public int? Status { get; set; }

                        /// <summary>
                        /// <para>The subdivision type of the entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_EVENT</para>
                        /// </summary>
                        [NameInMap("SubdividedType")]
                        [Validation(Required=false)]
                        public string SubdividedType { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the business event is being submitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Submitting")]
                        [Validation(Required=false)]
                        public bool? Submitting { get; set; }

                        /// <summary>
                        /// <para>The ID of the tenant to which it belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                        /// <summary>
                        /// <para>The category of the business entity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BIZ_PROCESS</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>The status of the business entity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>201</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public int? Status { get; set; }

                    /// <summary>
                    /// <para>The submission comment.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Add payment event</para>
                    /// </summary>
                    [NameInMap("SubmitComment")]
                    [Validation(Required=false)]
                    public string SubmitComment { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the business event is being submitted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Submitting")]
                    [Validation(Required=false)]
                    public bool? Submitting { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which it belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>The type of the business activity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public int? Type { get; set; }

                }

                /// <summary>
                /// <para>The list of business activity IDs associated with the fact table.</para>
                /// </summary>
                [NameInMap("BizProcessIds")]
                [Validation(Required=false)]
                public List<long?> BizProcessIds { get; set; }

                /// <summary>
                /// <para>The business time column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pay_time</para>
                /// </summary>
                [NameInMap("BizTimeColumn")]
                [Validation(Required=false)]
                public string BizTimeColumn { get; set; }

                /// <summary>
                /// <para>The business unit ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The Chinese name of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>支付事实表</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The calculation method of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ComputeType")]
                [Validation(Required=false)]
                public int? ComputeType { get; set; }

                /// <summary>
                /// <para>The information about the data domain to which the fact table belongs.</para>
                /// </summary>
                [NameInMap("DataDomain")]
                [Validation(Required=false)]
                public GetFactTableResponseBodyDataFactTableDTODataDomain DataDomain { get; set; }
                public class GetFactTableResponseBodyDataFactTableDTODataDomain : TeaModel {
                    /// <summary>
                    /// <para>The abbreviation of the data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>trd</para>
                    /// </summary>
                    [NameInMap("Abbreviation")]
                    [Validation(Required=false)]
                    public string Abbreviation { get; set; }

                    /// <summary>
                    /// <para>The ID of the business owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10002</para>
                    /// </summary>
                    [NameInMap("BizOwner")]
                    [Validation(Required=false)]
                    public string BizOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the business owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("BizOwnerName")]
                    [Validation(Required=false)]
                    public string BizOwnerName { get; set; }

                    /// <summary>
                    /// <para>The business unit ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7306990012783552</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>交易</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The ID of the data owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10003</para>
                    /// </summary>
                    [NameInMap("DataOwner")]
                    [Validation(Required=false)]
                    public string DataOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the data owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("DataOwnerName")]
                    [Validation(Required=false)]
                    public string DataOwnerName { get; set; }

                    /// <summary>
                    /// <para>The data domain description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The full Chinese name of the data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Transaction/Payment</para>
                    /// </summary>
                    [NameInMap("FullCn")]
                    [Validation(Required=false)]
                    public string FullCn { get; set; }

                    /// <summary>
                    /// <para>The full English name of the data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>trade/payment</para>
                    /// </summary>
                    [NameInMap("FullName")]
                    [Validation(Required=false)]
                    public string FullName { get; set; }

                    /// <summary>
                    /// <para>The creation time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:00:00</para>
                    /// </summary>
                    [NameInMap("GmtCreate")]
                    [Validation(Required=false)]
                    public string GmtCreate { get; set; }

                    /// <summary>
                    /// <para>The last modification time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:15:00</para>
                    /// </summary>
                    [NameInMap("GmtModified")]
                    [Validation(Required=false)]
                    public string GmtModified { get; set; }

                    /// <summary>
                    /// <para>The data domain ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>214510</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The ID of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The name of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The English name of the data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0a</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The ID of the O&amp;M owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the O&amp;M owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The name of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the parent data domain.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>102</para>
                    /// </summary>
                    [NameInMap("ParentDataDomainId")]
                    [Validation(Required=false)]
                    public long? ParentDataDomainId { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which it belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The ID of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10003</para>
                /// </summary>
                [NameInMap("DataOwner")]
                [Validation(Required=false)]
                public string DataOwner { get; set; }

                /// <summary>
                /// <para>The name of the data owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DataOwnerName")]
                [Validation(Required=false)]
                public string DataOwnerName { get; set; }

                /// <summary>
                /// <para>The partitioning strategy for derived metrics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bizdate</para>
                /// </summary>
                [NameInMap("DerivedIndexPartition")]
                [Validation(Required=false)]
                public string DerivedIndexPartition { get; set; }

                /// <summary>
                /// <para>The fact table description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Payment fact table description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The last modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>Indicates whether an event time field is included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("HasEventTimeAttribute")]
                [Validation(Required=false)]
                public bool? HasEventTimeAttribute { get; set; }

                /// <summary>
                /// <para>Indicates whether a production version is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("HasProd")]
                [Validation(Required=false)]
                public bool? HasProd { get; set; }

                /// <summary>
                /// <para>The ID of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether the main table is a parameterized view.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsBizMainTableParamView")]
                [Validation(Required=false)]
                public bool? IsBizMainTableParamView { get; set; }

                /// <summary>
                /// <para>The ID of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("LastModifier")]
                [Validation(Required=false)]
                public string LastModifier { get; set; }

                /// <summary>
                /// <para>The name of the last modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("LastModifierName")]
                [Validation(Required=false)]
                public string LastModifierName { get; set; }

                /// <summary>
                /// <para>The main table information of the fact table.</para>
                /// </summary>
                [NameInMap("MainTable")]
                [Validation(Required=false)]
                public GetFactTableResponseBodyDataFactTableDTOMainTable MainTable { get; set; }
                public class GetFactTableResponseBodyDataFactTableDTOMainTable : TeaModel {
                    /// <summary>
                    /// <para>The main table description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Payment details</para>
                    /// </summary>
                    [NameInMap("Desc")]
                    [Validation(Required=false)]
                    public string Desc { get; set; }

                    /// <summary>
                    /// <para>The globally unique identifier of the main table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_project_dev.payment</para>
                    /// </summary>
                    [NameInMap("Guid")]
                    [Validation(Required=false)]
                    public string Guid { get; set; }

                    /// <summary>
                    /// <para>Indicates whether it is a parameterized view.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsParamView")]
                    [Validation(Required=false)]
                    public bool? IsParamView { get; set; }

                    /// <summary>
                    /// <para>The modification timestamp of the main table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1797559200000</para>
                    /// </summary>
                    [NameInMap("LastModifierTime")]
                    [Validation(Required=false)]
                    public long? LastModifierTime { get; set; }

                    /// <summary>
                    /// <para>The ID of the associated project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7308813864180736</para>
                    /// </summary>
                    [NameInMap("ProjectId")]
                    [Validation(Required=false)]
                    public long? ProjectId { get; set; }

                    /// <summary>
                    /// <para>The ID of the source main table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>920</para>
                    /// </summary>
                    [NameInMap("TableId")]
                    [Validation(Required=false)]
                    public string TableId { get; set; }

                    /// <summary>
                    /// <para>The name of the main table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>payment</para>
                    /// </summary>
                    [NameInMap("TableName")]
                    [Validation(Required=false)]
                    public string TableName { get; set; }

                    /// <summary>
                    /// <para>The type of the source logical table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("TableType")]
                    [Validation(Required=false)]
                    public int? TableType { get; set; }

                }

                /// <summary>
                /// <para>The lifecycle of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>365</para>
                /// </summary>
                [NameInMap("ModelLifecycle")]
                [Validation(Required=false)]
                public int? ModelLifecycle { get; set; }

                /// <summary>
                /// <para>The model type of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ModelType")]
                [Validation(Required=false)]
                public int? ModelType { get; set; }

                /// <summary>
                /// <para>The English name of the fact table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Indicates whether publishing is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("NeedPublish")]
                [Validation(Required=false)]
                public bool? NeedPublish { get; set; }

                /// <summary>
                /// <para>The ID of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10004</para>
                /// </summary>
                [NameInMap("OpsOwner")]
                [Validation(Required=false)]
                public string OpsOwner { get; set; }

                /// <summary>
                /// <para>The name of the O&amp;M owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OpsOwnerName")]
                [Validation(Required=false)]
                public string OpsOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The name of the owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("OwnerName")]
                [Validation(Required=false)]
                public string OwnerName { get; set; }

                /// <summary>
                /// <para>The calculation period type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public int? PeriodType { get; set; }

                /// <summary>
                /// <para>The primary key field information of the fact table.</para>
                /// </summary>
                [NameInMap("PkAttribute")]
                [Validation(Required=false)]
                public GetFactTableResponseBodyDataFactTableDTOPkAttribute PkAttribute { get; set; }
                public class GetFactTableResponseBodyDataFactTableDTOPkAttribute : TeaModel {
                    /// <summary>
                    /// <para>The data type of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIGINT</para>
                    /// </summary>
                    [NameInMap("AttributeDataType")]
                    [Validation(Required=false)]
                    public string AttributeDataType { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is a partition field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AttributeIsPartition")]
                    [Validation(Required=false)]
                    public bool? AttributeIsPartition { get; set; }

                    /// <summary>
                    /// <para>The calculation logic of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>src.id</para>
                    /// </summary>
                    [NameInMap("AttributeLogic")]
                    [Validation(Required=false)]
                    public string AttributeLogic { get; set; }

                    /// <summary>
                    /// <para>The scope of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>public</para>
                    /// </summary>
                    [NameInMap("AttributeScope")]
                    [Validation(Required=false)]
                    public string AttributeScope { get; set; }

                    /// <summary>
                    /// <para>The order of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("AttributeSeq")]
                    [Validation(Required=false)]
                    public int? AttributeSeq { get; set; }

                    /// <summary>
                    /// <para>The code of the attribute type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("AttributeType")]
                    [Validation(Required=false)]
                    public int? AttributeType { get; set; }

                    /// <summary>
                    /// <para>The ID of the business owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10002</para>
                    /// </summary>
                    [NameInMap("BizOwner")]
                    [Validation(Required=false)]
                    public string BizOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the business owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("BizOwnerName")]
                    [Validation(Required=false)]
                    public string BizOwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the business activity to which the event belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223386</para>
                    /// </summary>
                    [NameInMap("BizProcessId")]
                    [Validation(Required=false)]
                    public long? BizProcessId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Payment number</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The ID of the data owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10003</para>
                    /// </summary>
                    [NameInMap("DataOwner")]
                    [Validation(Required=false)]
                    public string DataOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the data owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("DataOwnerName")]
                    [Validation(Required=false)]
                    public string DataOwnerName { get; set; }

                    /// <summary>
                    /// <para>The description of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Payment number description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The list of dimension association information for the primary key field.</para>
                    /// </summary>
                    [NameInMap("DimRelationDTOList")]
                    [Validation(Required=false)]
                    public List<GetFactTableResponseBodyDataFactTableDTOPkAttributeDimRelationDTOList> DimRelationDTOList { get; set; }
                    public class GetFactTableResponseBodyDataFactTableDTOPkAttributeDimRelationDTOList : TeaModel {
                        /// <summary>
                        /// <para>The default value for the association.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>-1</para>
                        /// </summary>
                        [NameInMap("AttributeDefaultValue")]
                        [Validation(Required=false)]
                        public string AttributeDefaultValue { get; set; }

                        /// <summary>
                        /// <para>The ID of the logical attribute.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>201</para>
                        /// </summary>
                        [NameInMap("AttributeId")]
                        [Validation(Required=false)]
                        public long? AttributeId { get; set; }

                        /// <summary>
                        /// <para>The ID of the dimension to which it belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>223396</para>
                        /// </summary>
                        [NameInMap("DimId")]
                        [Validation(Required=false)]
                        public long? DimId { get; set; }

                        /// <summary>
                        /// <para>Indicates whether a dependency exists.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("HaveDenepency")]
                        [Validation(Required=false)]
                        public bool? HaveDenepency { get; set; }

                        /// <summary>
                        /// <para>The ID of the referenced business object.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>103</para>
                        /// </summary>
                        [NameInMap("RefBizObjectId")]
                        [Validation(Required=false)]
                        public long? RefBizObjectId { get; set; }

                        /// <summary>
                        /// <para>The ID of the referenced dimension.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>223396</para>
                        /// </summary>
                        [NameInMap("RefDimId")]
                        [Validation(Required=false)]
                        public long? RefDimId { get; set; }

                        /// <summary>
                        /// <para>The associated dimension role.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>buyer</para>
                        /// </summary>
                        [NameInMap("RefDimRole")]
                        [Validation(Required=false)]
                        public string RefDimRole { get; set; }

                        /// <summary>
                        /// <para>The Chinese name of the associated dimension role.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Buyer</para>
                        /// </summary>
                        [NameInMap("RefDimRoleCn")]
                        [Validation(Required=false)]
                        public string RefDimRoleCn { get; set; }

                        /// <summary>
                        /// <para>The mapping method for the dimension partition.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TIME_ALIGN</para>
                        /// </summary>
                        [NameInMap("RefDimensionPartitionMappingType")]
                        [Validation(Required=false)]
                        public string RefDimensionPartitionMappingType { get; set; }

                        /// <summary>
                        /// <para>The handling method for unmatched associations.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("RelationType")]
                        [Validation(Required=false)]
                        public int? RelationType { get; set; }

                        /// <summary>
                        /// <para>The ID of the tenant to which it belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                    }

                    /// <summary>
                    /// <para>The dimension ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("DimensionId")]
                    [Validation(Required=false)]
                    public long? DimensionId { get; set; }

                    /// <summary>
                    /// <para>The creation time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:00:00</para>
                    /// </summary>
                    [NameInMap("GmtCreate")]
                    [Validation(Required=false)]
                    public string GmtCreate { get; set; }

                    /// <summary>
                    /// <para>The last modification time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-18 10:15:00</para>
                    /// </summary>
                    [NameInMap("GmtModified")]
                    [Validation(Required=false)]
                    public string GmtModified { get; set; }

                    /// <summary>
                    /// <para>Indicates whether a downstream dependency exists.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("HasChildDependence")]
                    [Validation(Required=false)]
                    public bool? HasChildDependence { get; set; }

                    /// <summary>
                    /// <para>Indicates whether online attributes exist.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("HasOnline")]
                    [Validation(Required=false)]
                    public bool? HasOnline { get; set; }

                    /// <summary>
                    /// <para>The popularity of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.5</para>
                    /// </summary>
                    [NameInMap("HotVal")]
                    [Validation(Required=false)]
                    public float? HotVal { get; set; }

                    /// <summary>
                    /// <para>The ID of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223391</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is a foreign key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsFk")]
                    [Validation(Required=false)]
                    public bool? IsFk { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field has a non-null constraint.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsNotNull")]
                    [Validation(Required=false)]
                    public bool? IsNotNull { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is a physical field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsPhysical")]
                    [Validation(Required=false)]
                    public bool? IsPhysical { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is a primary key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsPk")]
                    [Validation(Required=false)]
                    public bool? IsPk { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is duplicated with the parent dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsRepeat")]
                    [Validation(Required=false)]
                    public bool? IsRepeat { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field has a unique constraint.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsUnique")]
                    [Validation(Required=false)]
                    public bool? IsUnique { get; set; }

                    /// <summary>
                    /// <para>The ID of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("LastModifier")]
                    [Validation(Required=false)]
                    public string LastModifier { get; set; }

                    /// <summary>
                    /// <para>The name of the last modifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("LastModifierName")]
                    [Validation(Required=false)]
                    public string LastModifierName { get; set; }

                    /// <summary>
                    /// <para>The ID of the model to which the field belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223390</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The English name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aof_id</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The ID of the O&amp;M owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10004</para>
                    /// </summary>
                    [NameInMap("OpsOwner")]
                    [Validation(Required=false)]
                    public string OpsOwner { get; set; }

                    /// <summary>
                    /// <para>The name of the O&amp;M owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OpsOwnerName")]
                    [Validation(Required=false)]
                    public string OpsOwnerName { get; set; }

                    /// <summary>
                    /// <para>The ID of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The name of the owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sample user</para>
                    /// </summary>
                    [NameInMap("OwnerName")]
                    [Validation(Required=false)]
                    public string OwnerName { get; set; }

                    /// <summary>
                    /// <para>The partition sequence.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PartitionSeq")]
                    [Validation(Required=false)]
                    public int? PartitionSeq { get; set; }

                    /// <summary>
                    /// <para>The time partition type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PartitionType")]
                    [Validation(Required=false)]
                    public int? PartitionType { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the field is a recommended field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Recommend")]
                    [Validation(Required=false)]
                    public bool? Recommend { get; set; }

                    /// <summary>
                    /// <para>The remark of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Associated by customer code</para>
                    /// </summary>
                    [NameInMap("Remark")]
                    [Validation(Required=false)]
                    public string Remark { get; set; }

                    /// <summary>
                    /// <para>The validation status of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public int? Status { get; set; }

                    /// <summary>
                    /// <para>The name of the source table.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>s_res_geo</para>
                    /// </summary>
                    [NameInMap("Table")]
                    [Validation(Required=false)]
                    public string Table { get; set; }

                    /// <summary>
                    /// <para>The ID of the tenant to which it belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>The dimension attribute type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public int? Type { get; set; }

                }

                /// <summary>
                /// <para>The Chinese name of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transaction development project</para>
                /// </summary>
                [NameInMap("ProjectCn")]
                [Validation(Required=false)]
                public string ProjectCn { get; set; }

                /// <summary>
                /// <para>The ID of the associated project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7308813864180736</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

                /// <summary>
                /// <para>The English name of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_project</para>
                /// </summary>
                [NameInMap("ProjectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The development status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The suffix type of the table name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SuffixType")]
                [Validation(Required=false)]
                public int? SuffixType { get; set; }

                /// <summary>
                /// <para>The ID of the tenant to which it belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

            }

            /// <summary>
            /// <para>The scheduling configuration string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;modelId&quot;:223390,&quot;basicInfo&quot;:{&quot;logicalTableName&quot;:&quot;fct_c21c3ac0af&quot;,&quot;operatorType&quot;:&quot;ONE_SERVICE_SQL&quot;}}</para>
            /// </summary>
            [NameInMap("LogicalTableScheduleConfigJson")]
            [Validation(Required=false)]
            public string LogicalTableScheduleConfigJson { get; set; }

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
