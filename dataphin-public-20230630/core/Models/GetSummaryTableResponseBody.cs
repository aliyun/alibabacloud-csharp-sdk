// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetSummaryTableResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, use this code together with Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The basic information, granularity, and field structure of the specified aggregate table.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetSummaryTableResponseBodyData Data { get; set; }
        public class GetSummaryTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the business unit to which the aggregate table belongs. Use this value when calling GetSummaryTable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7306990012783552</para>
            /// </summary>
            [NameInMap("BizUnitId")]
            [Validation(Required=false)]
            public long? BizUnitId { get; set; }

            /// <summary>
            /// <para>The business description of the aggregate table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily aggregation of derived metrics for the joint debugging object</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The development status of the aggregate table. Valid values: DRAFT (draft), DEVELOPING (developing), and SUBMITTED (submitted).</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBMITTED</para>
            /// </summary>
            [NameInMap("DevStatus")]
            [Validation(Required=false)]
            public string DevStatus { get; set; }

            /// <summary>
            /// <para>The array of dimension table IDs that make up the statistical granularity.</para>
            /// </summary>
            [NameInMap("DimIds")]
            [Validation(Required=false)]
            public List<long?> DimIds { get; set; }

            /// <summary>
            /// <para>The Chinese name of the aggregate table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调对象c21c3ac0an_天_汇总表_天</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The Chinese name of the statistical granularity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调对象c21c3ac0an_天</para>
            /// </summary>
            [NameInMap("GranularityDisplayName")]
            [Validation(Required=false)]
            public string GranularityDisplayName { get; set; }

            /// <summary>
            /// <para>The ID of the statistical granularity. You can use this ID to identify aggregate tables of the same granularity. Do not use it as a ModelId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223551</para>
            /// </summary>
            [NameInMap("GranularityId")]
            [Validation(Required=false)]
            public long? GranularityId { get; set; }

            /// <summary>
            /// <para>The English name of the statistical granularity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aon_df</para>
            /// </summary>
            [NameInMap("GranularityName")]
            [Validation(Required=false)]
            public string GranularityName { get; set; }

            /// <summary>
            /// <para>The ID of the aggregate table. You can use this ID together with BizUnitId and Env to query details, or use it with ProjectId when taking the table offline or deleting it.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223553</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public long? ModelId { get; set; }

            /// <summary>
            /// <para>The lifecycle settings of the aggregate table. This field is empty if not configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36000</para>
            /// </summary>
            [NameInMap("ModelLifecycle")]
            [Validation(Required=false)]
            public int? ModelLifecycle { get; set; }

            /// <summary>
            /// <para>The English name of the aggregate table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dws_c21c3ac0aon</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of partition fields. For the time partition type, see TimePartitionType.</para>
            /// </summary>
            [NameInMap("Partitions")]
            [Validation(Required=false)]
            public List<GetSummaryTableResponseBodyDataPartitions> Partitions { get; set; }
            public class GetSummaryTableResponseBodyDataPartitions : TeaModel {
                /// <summary>
                /// <para>The ID of the logical field, which is used to identify a primary key or partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223554</para>
                /// </summary>
                [NameInMap("AttributeId")]
                [Validation(Required=false)]
                public long? AttributeId { get; set; }

                /// <summary>
                /// <para>The data type of the field. The specific type depends on the computing engine and field definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The Chinese name of the partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>时间分区</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The English name of the partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the associated dimension table. This field can be empty if no dimension table is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("RefDimensionId")]
                [Validation(Required=false)]
                public long? RefDimensionId { get; set; }

                /// <summary>
                /// <para>The English name of the role of the same dimension table in the current association.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dim_c21c3ac0an</para>
                /// </summary>
                [NameInMap("RefDimensionRole")]
                [Validation(Required=false)]
                public string RefDimensionRole { get; set; }

                /// <summary>
                /// <para>The Chinese name of the associated dimension role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>关联普通维度</para>
                /// </summary>
                [NameInMap("RefDimensionRoleDisplayName")]
                [Validation(Required=false)]
                public string RefDimensionRoleDisplayName { get; set; }

                /// <summary>
                /// <para>The sequence of the field within its field group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public int? Sequence { get; set; }

                /// <summary>
                /// <para>The time partition type. Valid values: 1 (day), 2 (hour), and 3 (minute). This field can be empty for non-time partition fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TimePartitionType")]
                [Validation(Required=false)]
                public int? TimePartitionType { get; set; }

            }

            /// <summary>
            /// <para>The period type of the aggregate table. Valid values: DAY (day), HOUR (hour), and MINUTE (minute).</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAY</para>
            /// </summary>
            [NameInMap("PeriodType")]
            [Validation(Required=false)]
            public string PeriodType { get; set; }

            /// <summary>
            /// <para>The physical columns and source mappings of the current aggregate table.</para>
            /// </summary>
            [NameInMap("PhysicalColumns")]
            [Validation(Required=false)]
            public List<GetSummaryTableResponseBodyDataPhysicalColumns> PhysicalColumns { get; set; }
            public class GetSummaryTableResponseBodyDataPhysicalColumns : TeaModel {
                /// <summary>
                /// <para>The data type of the field. The specific type depends on the computing engine and field definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The Chinese name of the physical column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>联调金额</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The ID of the physical column, used to identify the physical field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223522</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The ID of the dimension table associated with the physical column. This field is empty if no association exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("JoinDimId")]
                [Validation(Required=false)]
                public long? JoinDimId { get; set; }

                /// <summary>
                /// <para>The English name of the physical column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_amount</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The name of the corresponding partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds</para>
                /// </summary>
                [NameInMap("PartitionName")]
                [Validation(Required=false)]
                public string PartitionName { get; set; }

                /// <summary>
                /// <para>The name of the source column for the physical column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_amount</para>
                /// </summary>
                [NameInMap("SourceColumnName")]
                [Validation(Required=false)]
                public string SourceColumnName { get; set; }

                /// <summary>
                /// <para>The name of the source table for the physical column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("SourceTableName")]
                [Validation(Required=false)]
                public string SourceTableName { get; set; }

            }

            /// <summary>
            /// <para>The list of primary key fields of the aggregate table. The field order is identified by Sequence.</para>
            /// </summary>
            [NameInMap("PrimaryKeys")]
            [Validation(Required=false)]
            public List<GetSummaryTableResponseBodyDataPrimaryKeys> PrimaryKeys { get; set; }
            public class GetSummaryTableResponseBodyDataPrimaryKeys : TeaModel {
                /// <summary>
                /// <para>The ID of the logical field, which is used to identify a primary key or partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223555</para>
                /// </summary>
                [NameInMap("AttributeId")]
                [Validation(Required=false)]
                public long? AttributeId { get; set; }

                /// <summary>
                /// <para>The data type of the field. The specific type depends on the computing engine and field definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The Chinese name of the primary key field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_主键</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The English name of the primary key field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the associated dimension table. This field can be empty if no dimension table is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223396</para>
                /// </summary>
                [NameInMap("RefDimensionId")]
                [Validation(Required=false)]
                public long? RefDimensionId { get; set; }

                /// <summary>
                /// <para>The English name of the role of the same dimension table in the current association.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dim_c21c3ac0an</para>
                /// </summary>
                [NameInMap("RefDimensionRole")]
                [Validation(Required=false)]
                public string RefDimensionRole { get; set; }

                /// <summary>
                /// <para>The Chinese name of the associated dimension role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>关联普通维度</para>
                /// </summary>
                [NameInMap("RefDimensionRoleDisplayName")]
                [Validation(Required=false)]
                public string RefDimensionRoleDisplayName { get; set; }

                /// <summary>
                /// <para>The sequence of the field within its field group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Sequence")]
                [Validation(Required=false)]
                public int? Sequence { get; set; }

                /// <summary>
                /// <para>The time partition type. Valid values: 1 (day), 2 (hour), and 3 (minute). This field can be empty for non-time partition fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TimePartitionType")]
                [Validation(Required=false)]
                public int? TimePartitionType { get; set; }

            }

            /// <summary>
            /// <para>The ID of the project to which the aggregate table belongs. Use this value when calling OfflineSummaryTable, DeleteSummaryTable, and the subsequent GetModelAsyncResult.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7308813864180736</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the current request. The success of the business operation is determined by the Success field and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The description of the request result. If the request fails, use this message together with Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The trace ID of the current request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the current request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
