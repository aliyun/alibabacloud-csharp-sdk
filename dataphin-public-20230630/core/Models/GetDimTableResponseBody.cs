// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetDimTableResponseBody : TeaModel {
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
        /// <para>The dimension table details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetDimTableResponseBodyData Data { get; set; }
        public class GetDimTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of fields in the dimension table.</para>
            /// </summary>
            [NameInMap("AttributeList")]
            [Validation(Required=false)]
            public List<GetDimTableResponseBodyDataAttributeList> AttributeList { get; set; }
            public class GetDimTableResponseBodyDataAttributeList : TeaModel {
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
                /// <para>The ID of the business process to which the event belongs.</para>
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
                /// <para>客户编号</para>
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
                /// <para>Customer ID description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The list of dimension association information for the field.</para>
                /// </summary>
                [NameInMap("DimRelationDTOList")]
                [Validation(Required=false)]
                public List<GetDimTableResponseBodyDataAttributeListDimRelationDTOList> DimRelationDTOList { get; set; }
                public class GetDimTableResponseBodyDataAttributeListDimRelationDTOList : TeaModel {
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
                    /// <para>The ID of the associated dimension.</para>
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
                    /// <para>买家</para>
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
                    /// <para>The ID of the tenant to which the item belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The ID of the dimension.</para>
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
                /// <para>223397</para>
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
                /// <para>Indicates whether the field has a not null constraint.</para>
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
                /// <para>223396</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The English name of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_id</para>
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
                /// <para>The sequence of the partition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PartitionSeq")]
                [Validation(Required=false)]
                public int? PartitionSeq { get; set; }

                /// <summary>
                /// <para>The type of the time partition.</para>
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
                /// <para>The ID of the tenant to which the item belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("TenantId")]
                [Validation(Required=false)]
                public long? TenantId { get; set; }

                /// <summary>
                /// <para>The type code of the field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public int? Type { get; set; }

            }

            /// <summary>
            /// <para>The list of child dimensions.</para>
            /// </summary>
            [NameInMap("ChildDims")]
            [Validation(Required=false)]
            public List<GetDimTableResponseBodyDataChildDims> ChildDims { get; set; }
            public class GetDimTableResponseBodyDataChildDims : TeaModel {
                /// <summary>
                /// <para>The list of fields in the child dimension.</para>
                /// </summary>
                [NameInMap("AttributeList")]
                [Validation(Required=false)]
                public List<GetDimTableResponseBodyDataChildDimsAttributeList> AttributeList { get; set; }
                public class GetDimTableResponseBodyDataChildDimsAttributeList : TeaModel {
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
                    /// <para>The ID of the business process to which the event belongs.</para>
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
                    /// <para>客户编号</para>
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
                    /// <para>Customer ID description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The list of dimension relation information for the child dimension field.</para>
                    /// </summary>
                    [NameInMap("DimRelationDTOList")]
                    [Validation(Required=false)]
                    public List<GetDimTableResponseBodyDataChildDimsAttributeListDimRelationDTOList> DimRelationDTOList { get; set; }
                    public class GetDimTableResponseBodyDataChildDimsAttributeListDimRelationDTOList : TeaModel {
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
                        /// <para>The ID of the associated dimension.</para>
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
                        /// <para>买家</para>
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
                        /// <para>The ID of the tenant to which the item belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                    }

                    /// <summary>
                    /// <para>The ID of the dimension.</para>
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
                    /// <para>223397</para>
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
                    /// <para>Indicates whether the field has a not null constraint.</para>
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
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The English name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aon_id</para>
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
                    /// <para>The sequence of the partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PartitionSeq")]
                    [Validation(Required=false)]
                    public int? PartitionSeq { get; set; }

                    /// <summary>
                    /// <para>The type of the time partition.</para>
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
                    /// <para>The ID of the tenant to which the item belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>The type code of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public int? Type { get; set; }

                }

                /// <summary>
                /// <para>The Chinese name of the child dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>城市</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The ID of the child dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>406</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The English name of the child dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dim_city</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The basic information about the dimension table.</para>
            /// </summary>
            [NameInMap("DimDTO")]
            [Validation(Required=false)]
            public GetDimTableResponseBodyDataDimDTO DimDTO { get; set; }
            public class GetDimTableResponseBodyDataDimDTO : TeaModel {
                /// <summary>
                /// <para>Specifies whether version upgrade is allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AllowRebuild")]
                [Validation(Required=false)]
                public bool? AllowRebuild { get; set; }

                /// <summary>
                /// <para>The ID of the asset owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("AssetOwnerId")]
                [Validation(Required=false)]
                public string AssetOwnerId { get; set; }

                /// <summary>
                /// <para>The name of the asset owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("AssetOwnerName")]
                [Validation(Required=false)]
                public string AssetOwnerName { get; set; }

                /// <summary>
                /// <para>The ID of the dimension mapping attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223397</para>
                /// </summary>
                [NameInMap("AttributeId")]
                [Validation(Required=false)]
                public long? AttributeId { get; set; }

                /// <summary>
                /// <para>The business object ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>103</para>
                /// </summary>
                [NameInMap("BizObjectId")]
                [Validation(Required=false)]
                public long? BizObjectId { get; set; }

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
                /// <para>The Chinese name of the business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>交易</para>
                /// </summary>
                [NameInMap("BizUnitCn")]
                [Validation(Required=false)]
                public string BizUnitCn { get; set; }

                /// <summary>
                /// <para>The ID of the business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7306990012783552</para>
                /// </summary>
                [NameInMap("BizUnitId")]
                [Validation(Required=false)]
                public long? BizUnitId { get; set; }

                /// <summary>
                /// <para>The English name of the business unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade</para>
                /// </summary>
                [NameInMap("BizUnitName")]
                [Validation(Required=false)]
                public string BizUnitName { get; set; }

                /// <summary>
                /// <para>The list of dimensions.</para>
                /// </summary>
                [NameInMap("BridgeDimIds")]
                [Validation(Required=false)]
                public List<long?> BridgeDimIds { get; set; }

                /// <summary>
                /// <para>The Chinese name of the dimension table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>客户维度</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The type of the mapping column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("ColumnDataType")]
                [Validation(Required=false)]
                public string ColumnDataType { get; set; }

                /// <summary>
                /// <para>The calculation method of the dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AUTO</para>
                /// </summary>
                [NameInMap("ComputeType")]
                [Validation(Required=false)]
                public string ComputeType { get; set; }

                /// <summary>
                /// <para>The data domain information.</para>
                /// </summary>
                [NameInMap("DataDomain")]
                [Validation(Required=false)]
                public GetDimTableResponseBodyDataDimDTODataDomain DataDomain { get; set; }
                public class GetDimTableResponseBodyDataDimDTODataDomain : TeaModel {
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
                    /// <para>The ID of the business unit.</para>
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
                    /// <para>The description of the data domain.</para>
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
                    /// <para>交易/支付</para>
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
                    /// <para>The ID of the data domain.</para>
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
                    /// <para>The ID of the tenant to which the item belongs.</para>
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
                /// <para>The partitioning policy for derived metrics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bizdate</para>
                /// </summary>
                [NameInMap("DerivedIndexPartition")]
                [Validation(Required=false)]
                public string DerivedIndexPartition { get; set; }

                /// <summary>
                /// <para>The description of the dimension table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Customer dimension description</para>
                /// </summary>
                [NameInMap("Des")]
                [Validation(Required=false)]
                public string Des { get; set; }

                /// <summary>
                /// <para>The archiving logic.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds&lt;&quot;20260101&quot;</para>
                /// </summary>
                [NameInMap("DesignArchiveLogic")]
                [Validation(Required=false)]
                public string DesignArchiveLogic { get; set; }

                /// <summary>
                /// <para>The design creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:00:00</para>
                /// </summary>
                [NameInMap("DesignGmtCreate")]
                [Validation(Required=false)]
                public string DesignGmtCreate { get; set; }

                /// <summary>
                /// <para>The design modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-18 10:15:00</para>
                /// </summary>
                [NameInMap("DesignGmtModified")]
                [Validation(Required=false)]
                public string DesignGmtModified { get; set; }

                /// <summary>
                /// <para>Specifies whether archiving is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("DesignIsArchive")]
                [Validation(Required=false)]
                public bool? DesignIsArchive { get; set; }

                /// <summary>
                /// <para>The ID of the last design modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("DesignLastModifier")]
                [Validation(Required=false)]
                public string DesignLastModifier { get; set; }

                /// <summary>
                /// <para>The design lifecycle.</para>
                /// 
                /// <b>Example:</b>
                /// <para>365</para>
                /// </summary>
                [NameInMap("DesignLifecycle")]
                [Validation(Required=false)]
                public int? DesignLifecycle { get; set; }

                /// <summary>
                /// <para>The ID of the design owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("DesignOwner")]
                [Validation(Required=false)]
                public string DesignOwner { get; set; }

                /// <summary>
                /// <para>The design status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUBMITTED</para>
                /// </summary>
                [NameInMap("DesignStatus")]
                [Validation(Required=false)]
                public string DesignStatus { get; set; }

                /// <summary>
                /// <para>The development owner ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("DevOwnerId")]
                [Validation(Required=false)]
                public string DevOwnerId { get; set; }

                /// <summary>
                /// <para>The name of the development owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("DevOwnerName")]
                [Validation(Required=false)]
                public string DevOwnerName { get; set; }

                /// <summary>
                /// <para>The description of the dimension column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Customer identifier</para>
                /// </summary>
                [NameInMap("DimColumnDesc")]
                [Validation(Required=false)]
                public string DimColumnDesc { get; set; }

                /// <summary>
                /// <para>The name of the dimension column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>customer_id</para>
                /// </summary>
                [NameInMap("DimColumnName")]
                [Validation(Required=false)]
                public string DimColumnName { get; set; }

                /// <summary>
                /// <para>The name of the dimension primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("DimensionPk")]
                [Validation(Required=false)]
                public string DimensionPk { get; set; }

                /// <summary>
                /// <para>The Chinese name of the dimension primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>客户编号</para>
                /// </summary>
                [NameInMap("DimensionPkCn")]
                [Validation(Required=false)]
                public string DimensionPkCn { get; set; }

                /// <summary>
                /// <para>The data type of the primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DimensionPkDataType")]
                [Validation(Required=false)]
                public string DimensionPkDataType { get; set; }

                /// <summary>
                /// <para>The ID of the primary key attribute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223397</para>
                /// </summary>
                [NameInMap("DimensionPkId")]
                [Validation(Required=false)]
                public long? DimensionPkId { get; set; }

                /// <summary>
                /// <para>The calculation logic of the primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT src.rpc_id</para>
                /// </summary>
                [NameInMap("DimensionPkLogic")]
                [Validation(Required=false)]
                public string DimensionPkLogic { get; set; }

                /// <summary>
                /// <para>The source table of the primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s_res_geo</para>
                /// </summary>
                [NameInMap("DimensionPkSourceTable")]
                [Validation(Required=false)]
                public string DimensionPkSourceTable { get; set; }

                /// <summary>
                /// <para>The type of the dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NORMAL</para>
                /// </summary>
                [NameInMap("DimensionType")]
                [Validation(Required=false)]
                public string DimensionType { get; set; }

                /// <summary>
                /// <para>The list of dimension enumeration values.</para>
                /// </summary>
                [NameInMap("EnumDimensionValueList")]
                [Validation(Required=false)]
                public List<GetDimTableResponseBodyDataDimDTOEnumDimensionValueList> EnumDimensionValueList { get; set; }
                public class GetDimTableResponseBodyDataDimDTOEnumDimensionValueList : TeaModel {
                    /// <summary>
                    /// <para>The Chinese name of the enumeration member.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>已支付</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The description of the enumeration member.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Paid status description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The ID of the dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("DimensionId")]
                    [Validation(Required=false)]
                    public long? DimensionId { get; set; }

                    /// <summary>
                    /// <para>The description of the enumeration value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Paid</para>
                    /// </summary>
                    [NameInMap("EnumDesc")]
                    [Validation(Required=false)]
                    public string EnumDesc { get; set; }

                    /// <summary>
                    /// <para>The enumeration code.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PAID</para>
                    /// </summary>
                    [NameInMap("EnumValue")]
                    [Validation(Required=false)]
                    public string EnumValue { get; set; }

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
                    /// <para>The ID of the enumeration member.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>630</para>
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
                    /// <para>The English name of the enumeration member.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>paid</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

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
                    /// <para>The ID of the tenant to which the item belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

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
                /// <para>Specifies whether a production dimension already exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("HasProdDimTable")]
                [Validation(Required=false)]
                public bool? HasProdDimTable { get; set; }

                /// <summary>
                /// <para>The ID of the dimension table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Specifies whether it is a composite primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("IsCompositePk")]
                [Validation(Required=false)]
                public bool? IsCompositePk { get; set; }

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
                /// <para>The dimension hierarchy configuration information.</para>
                /// </summary>
                [NameInMap("LevelConfig")]
                [Validation(Required=false)]
                public GetDimTableResponseBodyDataDimDTOLevelConfig LevelConfig { get; set; }
                public class GetDimTableResponseBodyDataDimDTOLevelConfig : TeaModel {
                    /// <summary>
                    /// <para>The name of the child node field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>id</para>
                    /// </summary>
                    [NameInMap("ChildFieldName")]
                    [Validation(Required=false)]
                    public string ChildFieldName { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the hierarchy configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Region hierarchy</para>
                    /// </summary>
                    [NameInMap("Cn")]
                    [Validation(Required=false)]
                    public string Cn { get; set; }

                    /// <summary>
                    /// <para>The description of the hierarchy configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Region hierarchy description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The list of dimensions.</para>
                    /// </summary>
                    [NameInMap("DimensionList")]
                    [Validation(Required=false)]
                    public List<long?> DimensionList { get; set; }

                    /// <summary>
                    /// <para>The default value for empty hierarchy levels.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Uncategorized</para>
                    /// </summary>
                    [NameInMap("EmptyLevelDefaultValue")]
                    [Validation(Required=false)]
                    public string EmptyLevelDefaultValue { get; set; }

                    /// <summary>
                    /// <para>The filter condition for the hierarchy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>level&gt;0</para>
                    /// </summary>
                    [NameInMap("FilterCondition")]
                    [Validation(Required=false)]
                    public string FilterCondition { get; set; }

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
                    /// <para>Specifies whether the hierarchy includes leaf nodes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("HasLeaf")]
                    [Validation(Required=false)]
                    public bool? HasLeaf { get; set; }

                    /// <summary>
                    /// <para>The ID of the hierarchy configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>631</para>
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
                    /// <para>The maximum number of levels.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("MaxLevel")]
                    [Validation(Required=false)]
                    public int? MaxLevel { get; set; }

                    /// <summary>
                    /// <para>The name of the intermediate table for the hierarchy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_geo_mid</para>
                    /// </summary>
                    [NameInMap("MidTableName")]
                    [Validation(Required=false)]
                    public string MidTableName { get; set; }

                    /// <summary>
                    /// <para>The English name of the hierarchy configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>region</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the naming field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Region name</para>
                    /// </summary>
                    [NameInMap("NamingFieldCn")]
                    [Validation(Required=false)]
                    public string NamingFieldCn { get; set; }

                    /// <summary>
                    /// <para>The English name of the naming field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name</para>
                    /// </summary>
                    [NameInMap("NamingFieldName")]
                    [Validation(Required=false)]
                    public string NamingFieldName { get; set; }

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
                    /// <para>The name of the parent node field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>parent_id</para>
                    /// </summary>
                    [NameInMap("ParentFieldName")]
                    [Validation(Required=false)]
                    public string ParentFieldName { get; set; }

                    /// <summary>
                    /// <para>The ID of the project.</para>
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
                    /// <para>The condition for the root node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>parent_id=0</para>
                    /// </summary>
                    [NameInMap("RootCondition")]
                    [Validation(Required=false)]
                    public string RootCondition { get; set; }

                    /// <summary>
                    /// <para>The source primary key field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>id</para>
                    /// </summary>
                    [NameInMap("SourcePk")]
                    [Validation(Required=false)]
                    public string SourcePk { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the source primary key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Region code</para>
                    /// </summary>
                    [NameInMap("SourcePkCn")]
                    [Validation(Required=false)]
                    public string SourcePkCn { get; set; }

                    /// <summary>
                    /// <para>The data type of the source primary key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIGINT</para>
                    /// </summary>
                    [NameInMap("SourcePkDataType")]
                    [Validation(Required=false)]
                    public string SourcePkDataType { get; set; }

                    /// <summary>
                    /// <para>The source table for the hierarchy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>s_res_geo</para>
                    /// </summary>
                    [NameInMap("SourceTableName")]
                    [Validation(Required=false)]
                    public string SourceTableName { get; set; }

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
                    /// <para>The ID of the tenant to which the item belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                }

                /// <summary>
                /// <para>The main dimension ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>401</para>
                /// </summary>
                [NameInMap("MainDimId")]
                [Validation(Required=false)]
                public long? MainDimId { get; set; }

                /// <summary>
                /// <para>The English name of the dimension table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dim_c21c3ac0an</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Specifies whether publishing is required.</para>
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
                /// <para>The parent dimension ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>405</para>
                /// </summary>
                [NameInMap("ParentDimensionId")]
                [Validation(Required=false)]
                public long? ParentDimensionId { get; set; }

                /// <summary>
                /// <para>The dimension calculation period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DAY</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public string PeriodType { get; set; }

                /// <summary>
                /// <para>Specifies whether the physical column exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("PhysicalColumnExist")]
                [Validation(Required=false)]
                public bool? PhysicalColumnExist { get; set; }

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
                /// <para>The ID of the project.</para>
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
                /// <para>The Chinese name of the metric dimension role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>买家</para>
                /// </summary>
                [NameInMap("RoleCnForIndex")]
                [Validation(Required=false)]
                public string RoleCnForIndex { get; set; }

                /// <summary>
                /// <para>The metric dimension role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>buyer</para>
                /// </summary>
                [NameInMap("RoleForIndex")]
                [Validation(Required=false)]
                public string RoleForIndex { get; set; }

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
                /// <para>The ID of the tenant to which the item belongs.</para>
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
            /// <para>{&quot;modelId&quot;:223396,&quot;basicInfo&quot;:{&quot;logicalTableName&quot;:&quot;dim_c21c3ac0an&quot;,&quot;operatorType&quot;:&quot;ONE_SERVICE_SQL&quot;}}</para>
            /// </summary>
            [NameInMap("LogicalTableScheduleConfigJson")]
            [Validation(Required=false)]
            public string LogicalTableScheduleConfigJson { get; set; }

            /// <summary>
            /// <para>The parent dimension information.</para>
            /// </summary>
            [NameInMap("ParentDim")]
            [Validation(Required=false)]
            public GetDimTableResponseBodyDataParentDim ParentDim { get; set; }
            public class GetDimTableResponseBodyDataParentDim : TeaModel {
                /// <summary>
                /// <para>The list of fields of the parent dimension.</para>
                /// </summary>
                [NameInMap("AttributeList")]
                [Validation(Required=false)]
                public List<GetDimTableResponseBodyDataParentDimAttributeList> AttributeList { get; set; }
                public class GetDimTableResponseBodyDataParentDimAttributeList : TeaModel {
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
                    /// <para>The ID of the business process to which the event belongs.</para>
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
                    /// <para>客户编号</para>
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
                    /// <para>Customer ID description</para>
                    /// </summary>
                    [NameInMap("Des")]
                    [Validation(Required=false)]
                    public string Des { get; set; }

                    /// <summary>
                    /// <para>The list of dimension relation information for the parent dimension field.</para>
                    /// </summary>
                    [NameInMap("DimRelationDTOList")]
                    [Validation(Required=false)]
                    public List<GetDimTableResponseBodyDataParentDimAttributeListDimRelationDTOList> DimRelationDTOList { get; set; }
                    public class GetDimTableResponseBodyDataParentDimAttributeListDimRelationDTOList : TeaModel {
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
                        /// <para>The ID of the associated dimension.</para>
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
                        /// <para>买家</para>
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
                        /// <para>The ID of the tenant to which the item belongs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10001</para>
                        /// </summary>
                        [NameInMap("TenantId")]
                        [Validation(Required=false)]
                        public long? TenantId { get; set; }

                    }

                    /// <summary>
                    /// <para>The ID of the dimension.</para>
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
                    /// <para>223397</para>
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
                    /// <para>Indicates whether the field has a not null constraint.</para>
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
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The English name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0aon_id</para>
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
                    /// <para>The sequence of the partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PartitionSeq")]
                    [Validation(Required=false)]
                    public int? PartitionSeq { get; set; }

                    /// <summary>
                    /// <para>The type of the time partition.</para>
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
                    /// <para>The ID of the tenant to which the item belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10001</para>
                    /// </summary>
                    [NameInMap("TenantId")]
                    [Validation(Required=false)]
                    public long? TenantId { get; set; }

                    /// <summary>
                    /// <para>The type code of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public int? Type { get; set; }

                }

                /// <summary>
                /// <para>The Chinese name of the parent dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>省份</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The parent dimension ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>405</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>The English name of the parent dimension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dim_province</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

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
