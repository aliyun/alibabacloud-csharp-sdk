// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class CreateAuditLogExportRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token. The same token for the same instance returns the same export task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-export-request-1</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-example</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The end time of the export task. The time must be in RFC 3339 format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The export format. Valid values: CSV, JSONL, and PARQUET. Default value: CSV.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CSV</para>
        /// </summary>
        [NameInMap("ExportFormat")]
        [Validation(Required=false)]
        public string ExportFormat { get; set; }

        /// <summary>
        /// <para>The list of fields to export.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;account&quot;,&quot;db_name&quot;,&quot;sql_command_type&quot;]</para>
        /// </summary>
        [NameInMap("Fields")]
        [Validation(Required=false)]
        public List<string> Fields { get; set; }

        /// <summary>
        /// <para>The filter conditions. The conditions must be consistent with those in QueryAuditLogs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;,&quot;Values&quot;:[&quot;example_user&quot;],&quot;Filters&quot;:[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}]}</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public CreateAuditLogExportRequestFilter Filter { get; set; }
        public class CreateAuditLogExportRequestFilter : TeaModel {
            /// <summary>
            /// <para>The field name allowed by the current schema. This field is not used for logical filter operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The one-level scalar subconditions for AND, OR, and NOT.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}]</para>
            /// </summary>
            [NameInMap("Filters")]
            [Validation(Required=false)]
            public List<CreateAuditLogExportRequestFilterFilters> Filters { get; set; }
            public class CreateAuditLogExportRequestFilterFilters : TeaModel {
                /// <summary>
                /// <para>The field name allowed by the current schema. This field is not used for logical filter operators.</para>
                /// 
                /// <b>Example:</b>
                /// <para>account</para>
                /// </summary>
                [NameInMap("Field")]
                [Validation(Required=false)]
                public string Field { get; set; }

                /// <summary>
                /// <para>The filter operator. Use the SupportedOperators for the field in the current schema. Logical conditions support only one level of scalar subconditions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EQ</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>The value used for single-value filtering, encoded as a string based on the field type. This parameter is not used for IN, NOT_IN, or BETWEEN.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_user</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The filter operator. Use the SupportedOperators for the field in the current schema. Logical conditions support only one level of scalar subconditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EQ</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The value used for single-value filtering, encoded as a string based on the field type. This parameter is not used for IN, NOT_IN, or BETWEEN.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_user</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

            /// <summary>
            /// <para>The list of values for IN, NOT_IN, or BETWEEN. For BETWEEN, two boundary values are used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example_user&quot;]</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The list of sorting rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;account&quot;,&quot;Direction&quot;:&quot;DESC&quot;}]</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public List<CreateAuditLogExportRequestOrderBy> OrderBy { get; set; }
        public class CreateAuditLogExportRequestOrderBy : TeaModel {
            /// <summary>
            /// <para>The sort direction. Valid values: ASC and DESC. The value must be consistent with the sort fields allowed by the current operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESC</para>
            /// </summary>
            [NameInMap("Direction")]
            [Validation(Required=false)]
            public string Direction { get; set; }

            /// <summary>
            /// <para>The field name allowed by the current schema. This field is not used for logical filter operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

        }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The start time of the export task. The time must be in RFC 3339 format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

    }

}
