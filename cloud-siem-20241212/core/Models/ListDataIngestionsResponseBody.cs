// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ListDataIngestionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of data ingestions.</para>
        /// </summary>
        [NameInMap("DataIngestions")]
        [Validation(Required=false)]
        public List<ListDataIngestionsResponseBodyDataIngestions> DataIngestions { get; set; }
        public class ListDataIngestionsResponseBodyDataIngestions : TeaModel {
            /// <summary>
            /// <para>The activation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1733269771123</para>
            /// </summary>
            [NameInMap("ActiveTime")]
            [Validation(Required=false)]
            public long? ActiveTime { get; set; }

            /// <summary>
            /// <para>The number of associated security capabilities.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("CapacityCount")]
            [Validation(Required=false)]
            public int? CapacityCount { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1733269771123</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the data ingestion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alibaba_cloud_sas_netstat_ingestion_173326*******</para>
            /// </summary>
            [NameInMap("DataIngestionId")]
            [Validation(Required=false)]
            public string DataIngestionId { get; set; }

            /// <summary>
            /// <para>The data ingestion mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>realtime</description></item>
            /// <item><description>scan</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>realtime</para>
            /// </summary>
            [NameInMap("DataIngestionMode")]
            [Validation(Required=false)]
            public string DataIngestionMode { get; set; }

            /// <summary>
            /// <para>Indicates whether the data ingestion mode can be edited.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DataIngestionModeEditable")]
            [Validation(Required=false)]
            public bool? DataIngestionModeEditable { get; set; }

            /// <summary>
            /// <para>The data ingestion state. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ingested</description></item>
            /// <item><description>uningested</description></item>
            /// <item><description>abnormal</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ingested</para>
            /// </summary>
            [NameInMap("DataIngestionState")]
            [Validation(Required=false)]
            public string DataIngestionState { get; set; }

            /// <summary>
            /// <para>The status code for the abnormal data ingestion state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UserUnauthorized</para>
            /// </summary>
            [NameInMap("DataIngestionStateCode")]
            [Validation(Required=false)]
            public string DataIngestionStateCode { get; set; }

            /// <summary>
            /// <para>The data accessed state. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>enabled: Enabled.</description></item>
            /// <item><description>disabled: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("DataIngestionStatus")]
            [Validation(Required=false)]
            public string DataIngestionStatus { get; set; }

            /// <summary>
            /// <para>The ID of the data ingestion template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alibaba_cloud_sas_netstat_ingestion</para>
            /// </summary>
            [NameInMap("DataIngestionTemplateId")]
            [Validation(Required=false)]
            public string DataIngestionTemplateId { get; set; }

            /// <summary>
            /// <para>The data ingestion type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>preset</description></item>
            /// <item><description>custom</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>preset</para>
            /// </summary>
            [NameInMap("DataIngestionType")]
            [Validation(Required=false)]
            public string DataIngestionType { get; set; }

            /// <summary>
            /// <para>Indicates whether the data source can be edited.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DataSourceEditable")]
            [Validation(Required=false)]
            public bool? DataSourceEditable { get; set; }

            /// <summary>
            /// <para>The ID of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-scpfegri73oyoknbc90c</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <para>Indicates whether the normalization rule can be edited.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NormalizationRuleEditable")]
            [Validation(Required=false)]
            public bool? NormalizationRuleEditable { get; set; }

            /// <summary>
            /// <para>The ID of the normalization rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nr-0aywiqdtaqdvwac7xkbjsf3a</para>
            /// </summary>
            [NameInMap("NormalizationRuleId")]
            [Validation(Required=false)]
            public string NormalizationRuleId { get; set; }

            /// <summary>
            /// <para>The product ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alibaba_cloud_sas</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public string ProductId { get; set; }

            /// <summary>
            /// <para>The ID of the data source in real-time mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-scpfegri73oyoknbc90c</para>
            /// </summary>
            [NameInMap("RealtimeDataSourceId")]
            [Validation(Required=false)]
            public string RealtimeDataSourceId { get; set; }

            /// <summary>
            /// <para>The ID of the data source in scan mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-scpfegri73oyoknbc90c</para>
            /// </summary>
            [NameInMap("ScanDataSourceId")]
            [Validation(Required=false)]
            public string ScanDataSourceId { get; set; }

            /// <summary>
            /// <para>The stream job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>73a78aa245e3b1299d6ceed093de7bd8</para>
            /// </summary>
            [NameInMap("StreamJobId")]
            [Validation(Required=false)]
            public string StreamJobId { get; set; }

            /// <summary>
            /// <para>The update time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1733269771123</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public long? UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6276D891-*****-55B2-87B9-74D413F7****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
