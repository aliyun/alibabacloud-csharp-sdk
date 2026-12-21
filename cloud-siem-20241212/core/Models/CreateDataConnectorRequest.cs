// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class CreateDataConnectorRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the configuration item for the Kafka or S3 instance connected to the collector in the multi-cloud configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kafkaconsumer-ap-guangzhou.cls.tencentyun.com:9095_xxxxx</para>
        /// </summary>
        [NameInMap("AuthConfigId")]
        [Validation(Required=false)]
        public string AuthConfigId { get; set; }

        /// <summary>
        /// <para>The cloud service to which the authentication configuration belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>salesForceRestAPI</para>
        /// </summary>
        [NameInMap("AuthConfigProduct")]
        [Validation(Required=false)]
        public string AuthConfigProduct { get; set; }

        /// <summary>
        /// <para>The name of the authentication vendor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SALESFORCE</para>
        /// </summary>
        [NameInMap("AuthConfigVendor")]
        [Validation(Required=false)]
        public string AuthConfigVendor { get; set; }

        /// <summary>
        /// <para>The configuration information of the collector.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;endpoint&quot;:&quot;kafkaconsumer-ap-guangzhou.cls.tencentyun.com:9095&quot;,&quot;topics&quot;:&quot;topic1&quot;,&quot;valueType&quot;:&quot;json&quot;}&quot;</para>
        /// </summary>
        [NameInMap("DataConnectorConfig")]
        [Validation(Required=false)]
        public string DataConnectorConfig { get; set; }

        /// <summary>
        /// <para>The enabled status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>enabled</description></item>
        /// <item><description>disabled</description></item>
        /// </list>
        /// <para>Default value: enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("DataConnectorStatus")]
        [Validation(Required=false)]
        public string DataConnectorStatus { get; set; }

        /// <summary>
        /// <para>The type of the collector. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>oss</description></item>
        /// <item><description>s3</description></item>
        /// <item><description>kafka</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kafka</para>
        /// </summary>
        [NameInMap("DataConnectorType")]
        [Validation(Required=false)]
        public string DataConnectorType { get; set; }

        /// <summary>
        /// <para>The ID of the destination data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds-0007ct2j06dmp3e87y2p</para>
        /// </summary>
        [NameInMap("DestDataSourceId")]
        [Validation(Required=false)]
        public string DestDataSourceId { get; set; }

        /// <summary>
        /// <para>The language of the response message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The project of the destination data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun-cloudsiem-data-173326*******-cn-hangzhou</para>
        /// </summary>
        [NameInMap("LogProjectName")]
        [Validation(Required=false)]
        public string LogProjectName { get; set; }

        /// <summary>
        /// <para>The region of the destination data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("LogRegionId")]
        [Validation(Required=false)]
        public string LogRegionId { get; set; }

        /// <summary>
        /// <para>The Logstore of the destination data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-rds-sqlaudit</para>
        /// </summary>
        [NameInMap("LogStoreName")]
        [Validation(Required=false)]
        public string LogStoreName { get; set; }

        /// <summary>
        /// <para>The region of the data management center for threat analysis. You must select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland.</description></item>
        /// <item><description>ap-southeast-1: Assets are located outside the Chinese mainland.</description></item>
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
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The type of the source data source. Examples:</para>
        /// <list type="bullet">
        /// <item><description>oss</description></item>
        /// <item><description>kafka</description></item>
        /// <item><description>s3</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss</para>
        /// </summary>
        [NameInMap("SrcDataType")]
        [Validation(Required=false)]
        public string SrcDataType { get; set; }

    }

}
