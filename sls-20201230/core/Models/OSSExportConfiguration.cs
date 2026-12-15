// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class OSSExportConfiguration : TeaModel {
        /// <summary>
        /// <para>The start time of the time range. If the value is set to 1, the shipping starts from the first entry of data in the Logstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1718380800</para>
        /// </summary>
        [NameInMap("fromTime")]
        [Validation(Required=false)]
        public long? FromTime { get; set; }

        /// <summary>
        /// <para>The name of the Logstore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-logstore</para>
        /// </summary>
        [NameInMap("logstore")]
        [Validation(Required=false)]
        public string Logstore { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role used to read Simple Log Service data. Specify the ARN of your RAM role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890:role/aliyunlogdefaultrole</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The configuration for shipping data to OSS.</para>
        /// </summary>
        [NameInMap("sink")]
        [Validation(Required=false)]
        public OSSExportConfigurationSink Sink { get; set; }
        public class OSSExportConfigurationSink : TeaModel {
            /// <summary>
            /// <para>OSS Bucket</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-bucket</para>
            /// </summary>
            [NameInMap("bucket")]
            [Validation(Required=false)]
            public string Bucket { get; set; }

            /// <summary>
            /// <para>The shipping interval. Valid values: 300 to 900. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("bufferInterval")]
            [Validation(Required=false)]
            public long? BufferInterval { get; set; }

            /// <summary>
            /// <para>The size of the shipped object. Valid values: 5 to 256. Unit: MB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>256</para>
            /// </summary>
            [NameInMap("bufferSize")]
            [Validation(Required=false)]
            public long? BufferSize { get; set; }

            /// <summary>
            /// <para>The compression type. Four compression types are supported: snappy, gzip, zstd, and none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>snappy</para>
            /// </summary>
            [NameInMap("compressionType")]
            [Validation(Required=false)]
            public string CompressionType { get; set; }

            /// <summary>
            /// <para>The content details of the OSS object. Note: The value of this parameter is in JSON format and must be updated based on the value of the contentType parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;null&quot;:&quot;-&quot;,&quot;header&quot;:false,&quot;lineFeed&quot;:&quot;\n&quot;,&quot;quote&quot;:&quot;&quot;,&quot;delimiter&quot;:&quot;,&quot;,&quot;columns&quot;:[&quot;a&quot;,&quot;b&quot;,&quot;c&quot;,&quot;d&quot;]}</para>
            /// </summary>
            [NameInMap("contentDetail")]
            [Validation(Required=false)]
            public Dictionary<string, object> ContentDetail { get; set; }

            /// <summary>
            /// <para>The storage format of the OSS object. Four formats are supported: json, parquet, csv, and orc.</para>
            /// 
            /// <b>Example:</b>
            /// <para>csv</para>
            /// </summary>
            [NameInMap("contentType")]
            [Validation(Required=false)]
            public string ContentType { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The delayed shipping time.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This field is deprecated.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("delaySec")]
            [Validation(Required=false)]
            [Obsolete]
            public long? DelaySec { get; set; }

            /// <summary>
            /// <para>The delayed shipping time. The specified time cannot exceed the data retention period of the destination Logstore.</para>
            /// 
            /// <b>Example:</b>
            /// <para>900</para>
            /// </summary>
            [NameInMap("delaySeconds")]
            [Validation(Required=false)]
            public long? DelaySeconds { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable dynamic partitioning. This parameter takes effect only for OSS data shipping.</para>
            /// 
            /// <b>Example:</b>
            /// <para>service=${service}/%Y/%m/%d/%H/%M</para>
            /// </summary>
            [NameInMap("enableDynamicPartition")]
            [Validation(Required=false)]
            public bool? EnableDynamicPartition { get; set; }

            /// <summary>
            /// <list type="bullet">
            /// <item><description>The OSS endpoint. Only internal OSS endpoints in the same region are supported. For more information, see <a href="https://help.aliyun.com/document_detail/31837.html">OSS regions and endpoints</a>. The value format is <c>http://+OSS endpoint</c>.</description></item>
            /// <item><description>The OSS-HDFS endpoint. Only internal OSS-HDFS endpoints in the same region are supported.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://oss-cn-hangzhou-internal.aliyuncs.com">https://oss-cn-hangzhou-internal.aliyuncs.com</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The directory for failed data. This parameter takes effect only for OSS data shipping.</para>
            /// 
            /// <b>Example:</b>
            /// <para>error/{errorType}/</para>
            /// </summary>
            [NameInMap("errorOutputPrefix")]
            [Validation(Required=false)]
            public string ErrorOutputPrefix { get; set; }

            /// <summary>
            /// <para>The partition format. For more information, see <a href="https://help.aliyun.com/document_detail/371934.html">Partition format</a>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>%Y/%m/%d/%H/%M</para>
            /// </summary>
            [NameInMap("pathFormat")]
            [Validation(Required=false)]
            public string PathFormat { get; set; }

            /// <summary>
            /// <para>The type of the partition format.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>time</para>
            /// </summary>
            [NameInMap("pathFormatType")]
            [Validation(Required=false)]
            public string PathFormatType { get; set; }

            /// <summary>
            /// <para>The prefix of the OSS object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prefix-demo/</para>
            /// </summary>
            [NameInMap("prefix")]
            [Validation(Required=false)]
            public string Prefix { get; set; }

            /// <summary>
            /// <para>The ARN of the RAM role used to write data to OSS. Specify the ARN of your RAM role.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::1234567890:role/aliyunlogdefaultrole</para>
            /// </summary>
            [NameInMap("roleArn")]
            [Validation(Required=false)]
            public string RoleArn { get; set; }

            /// <summary>
            /// <para>The suffix of the OSS object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>.json</para>
            /// </summary>
            [NameInMap("suffix")]
            [Validation(Required=false)]
            public string Suffix { get; set; }

            /// <summary>
            /// <para>The time zone. For more information, see <a href="https://help.aliyun.com/document_detail/375323.html">Time zone list</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>+0800</para>
            /// </summary>
            [NameInMap("timeZone")]
            [Validation(Required=false)]
            public string TimeZone { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to use secure transport.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("sourceSecureTransport")]
        [Validation(Required=false)]
        public bool? SourceSecureTransport { get; set; }

        /// <summary>
        /// <para>The end time of the time range. If the value is set to 0, the task runs continuously until it is manually stopped.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1718380800</para>
        /// </summary>
        [NameInMap("toTime")]
        [Validation(Required=false)]
        public long? ToTime { get; set; }

    }

}
