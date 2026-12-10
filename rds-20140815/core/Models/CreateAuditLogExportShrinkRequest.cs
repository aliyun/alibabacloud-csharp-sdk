// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class CreateAuditLogExportShrinkRequest : TeaModel {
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
        public string FieldsShrink { get; set; }

        /// <summary>
        /// <para>The filter conditions. The conditions must be consistent with those in QueryAuditLogs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;,&quot;Values&quot;:[&quot;example_user&quot;],&quot;Filters&quot;:[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}]}</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public string FilterShrink { get; set; }

        /// <summary>
        /// <para>The list of sorting rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;account&quot;,&quot;Direction&quot;:&quot;DESC&quot;}]</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderByShrink { get; set; }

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
