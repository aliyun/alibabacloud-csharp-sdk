// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class CreateDataIngestionRequest : TeaModel {
        /// <summary>
        /// <para>The number of associated security capabilities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("CapacityCount")]
        [Validation(Required=false)]
        public int? CapacityCount { get; set; }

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
        /// <para>The status code of the data ingestion exception.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UserUnauthorized</para>
        /// </summary>
        [NameInMap("DataIngestionStateCode")]
        [Validation(Required=false)]
        public string DataIngestionStateCode { get; set; }

        /// <summary>
        /// <para>The data ingestion type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>preset</description></item>
        /// <item><description>custom</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("DataIngestionType")]
        [Validation(Required=false)]
        public string DataIngestionType { get; set; }

        /// <summary>
        /// <para>Specifies whether the data source can be edited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DataSourceEditable")]
        [Validation(Required=false)]
        public bool? DataSourceEditable { get; set; }

        /// <summary>
        /// <para>The ID of the data source.
        /// Note: This parameter is actually required. If you do not specify this parameter, the API returns a 400 error: &quot;The specified DataSourceId is invalid.&quot;.
        /// Before calling this operation, you must call the CreateDataSource operation to create a data source and obtain the data source ID.
        /// For custom ingestion, you can only select non-central data sources. If you select a central data source, the operation returns an error indicating that the data source origin is invalid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds-3g6lyf4eonngyohaq7tr</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <para>The language of the response message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese.</description></item>
        /// <item><description><b>en</b>: English.
        /// Note: This parameter is actually required. If you do not specify this parameter, the API returns a 400 error: &quot;The specified Lang can not be empty.&quot;.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>Specifies whether the normalization rule can be edited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NormalizationRuleEditable")]
        [Validation(Required=false)]
        public bool? NormalizationRuleEditable { get; set; }

        /// <summary>
        /// <para>The ID of the normalization rule.
        /// Before calling this operation, you must call the CreateNormalizationRule operation to create a normalization rule and obtain the normalization rule ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nr-hdmady54piigkjfv17yp</para>
        /// </summary>
        [NameInMap("NormalizationRuleId")]
        [Validation(Required=false)]
        public string NormalizationRuleId { get; set; }

        /// <summary>
        /// <para>The ID of the product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alibaba_cloud_sas</para>
        /// </summary>
        [NameInMap("ProductId")]
        [Validation(Required=false)]
        public string ProductId { get; set; }

        /// <summary>
        /// <para>The location of the data management center for threat analysis. You must select the location of the management center based on the region where your assets reside. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland.</description></item>
        /// <item><description>ap-southeast-1: Assets are located in regions outside the Chinese mainland.</description></item>
        /// <item><description>cn-shanghai: The actual valid value. RegionId represents the concept of the management center location, which is a different dimension from the API endpoint region (cn-shanghai).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the user whose perspective the administrator switches to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>173326*******</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The ID of the data source in scan mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds-014frtpy28m5ct2eoyo1</para>
        /// </summary>
        [NameInMap("ScanDataSourceId")]
        [Validation(Required=false)]
        public string ScanDataSourceId { get; set; }

        /// <summary>
        /// <para>The ID of the stream job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>802c0129b6cfd50861d4b25deea29afb</para>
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

}
