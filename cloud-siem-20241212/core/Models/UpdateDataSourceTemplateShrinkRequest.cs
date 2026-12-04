// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class UpdateDataSourceTemplateShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically discover new users. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>enabled: Enabled.</description></item>
        /// <item><description>disabled: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("AutoScanNew")]
        [Validation(Required=false)]
        public string AutoScanNew { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically discover new data sources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DataSourceRecognizeEnabled")]
        [Validation(Required=false)]
        public bool? DataSourceRecognizeEnabled { get; set; }

        /// <summary>
        /// <para>The ID of the data source template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alibaba_cloud_actiontrail_event_ingestion</para>
        /// </summary>
        [NameInMap("DataSourceTemplateId")]
        [Validation(Required=false)]
        public string DataSourceTemplateId { get; set; }

        /// <summary>
        /// <para>The name of the data source template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alibaba_cloud_actiontrail_event_ingestion</para>
        /// </summary>
        [NameInMap("DataSourceTemplateName")]
        [Validation(Required=false)]
        public string DataSourceTemplateName { get; set; }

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
        /// <para>The matching rule for Simple Log Service project names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun-cloudsiem-data-173326*******</para>
        /// </summary>
        [NameInMap("LogProjectPattern")]
        [Validation(Required=false)]
        public string LogProjectPattern { get; set; }

        /// <summary>
        /// <para>The list of log storage region IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("LogRegionIds")]
        [Validation(Required=false)]
        public string LogRegionIds { get; set; }

        /// <summary>
        /// <para>The matching rule for Simple Log Service Logstore names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>audit-activity</para>
        /// </summary>
        [NameInMap("LogStorePattern")]
        [Validation(Required=false)]
        public string LogStorePattern { get; set; }

        /// <summary>
        /// <para>The list of user IDs for batch data ingestion.</para>
        /// </summary>
        [NameInMap("LogUserIds")]
        [Validation(Required=false)]
        public string LogUserIdsShrink { get; set; }

        /// <summary>
        /// <para>The region where the data management center of Threat Analysis is located. You must select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland.</description></item>
        /// <item><description>ap-southeast-1: Assets are located in regions outside the Chinese mainland.</description></item>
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

    }

}
