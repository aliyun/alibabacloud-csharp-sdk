// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeAuditLogRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The ID of the cluster. The cluster is of Enterprise Edition, Basic Edition, or Data Lakehouse Edition.
        /// &lt;props=&quot;intl&quot;&gt;The ID of the Data Lakehouse Edition cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-t4nj8619bz2w3****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The list.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeAuditLogRecordsResponseBodyItems> Items { get; set; }
        public class DescribeAuditLogRecordsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The communication ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14356****</para>
            /// </summary>
            [NameInMap("ConnId")]
            [Validation(Required=false)]
            public string ConnId { get; set; }

            /// <summary>
            /// <para>The name of the database in which the target SQL statement is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>adb_demo</para>
            /// </summary>
            [NameInMap("DBName")]
            [Validation(Required=false)]
            public string DBName { get; set; }

            /// <summary>
            /// <list type="bullet">
            /// <item><description>For Serverless SQL execution, this field is returned and indicates the error code if an exception occurs.</description></item>
            /// <item><description>For data warehouse instance SQL execution, this field is not returned if an exception occurs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>XX_ERROR</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <list type="bullet">
            /// <item><description>For Serverless SQL execution, this field is returned and indicates the error message if an exception occurs.</description></item>
            /// <item><description>For data warehouse instance SQL execution, this field is not returned if an exception occurs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>line 1:8: Column &quot;xxx&quot; cannot be resolved. Did you mean &quot;xxx&quot; or &quot;xxxx&quot;?</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The start time when the target SQL statement is executed. The time is displayed in the local time zone and in the yyyy-MM-dd HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-08-12 10:10:00</para>
            /// </summary>
            [NameInMap("ExecuteTime")]
            [Validation(Required=false)]
            public string ExecuteTime { get; set; }

            /// <summary>
            /// <para>The start time when the target SQL statement is executed. The value is a timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1774600396584</para>
            /// </summary>
            [NameInMap("ExecuteTimestamp")]
            [Validation(Required=false)]
            public long? ExecuteTimestamp { get; set; }

            /// <summary>
            /// <para>Indicates whether diagnostic information is included.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("HasDiagnosticInfo")]
            [Validation(Required=false)]
            public bool? HasDiagnosticInfo { get; set; }

            /// <summary>
            /// <para>The IP address and port number of the client that executes the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100.104.XX.XX:43908</para>
            /// </summary>
            [NameInMap("HostAddress")]
            [Validation(Required=false)]
            public string HostAddress { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>202106081752021720161662490345362390</para>
            /// </summary>
            [NameInMap("ProcessID")]
            [Validation(Required=false)]
            public string ProcessID { get; set; }

            /// <summary>
            /// <para>The details of the SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT * FROM adb_hdfs_import_source</para>
            /// </summary>
            [NameInMap("SQLText")]
            [Validation(Required=false)]
            public string SQLText { get; set; }

            /// <summary>
            /// <para>The type of the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT</para>
            /// </summary>
            [NameInMap("SQLType")]
            [Validation(Required=false)]
            public string SQLType { get; set; }

            /// <summary>
            /// <para>Indicates whether the target SQL statement is successfully executed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The execution is successful.</description></item>
            /// <item><description><b>false</b>: The execution fails.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Succeed")]
            [Validation(Required=false)]
            public string Succeed { get; set; }

            /// <summary>
            /// <para>The execution duration of the target SQL statement. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>216</para>
            /// </summary>
            [NameInMap("TotalTime")]
            [Validation(Required=false)]
            public string TotalTime { get; set; }

            /// <summary>
            /// <para>The username of the user who executes the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("User")]
            [Validation(Required=false)]
            public string User { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public string PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8A564B7F-8C00-43C0-8EC5-919FBB70573</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6974</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

    }

}
