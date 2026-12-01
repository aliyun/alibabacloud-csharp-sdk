// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasAttachRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>67e280fb866f097cf07d****</para>
        /// </summary>
        [NameInMap("ApplicationId")]
        [Validation(Required=false)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// <para>The region ID of the onboarded asset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("AttachRegionId")]
        [Validation(Required=false)]
        public string AttachRegionId { get; set; }

        /// <summary>
        /// <para>The accessed state of the RASP probe. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: All onboarded.</description></item>
        /// <item><description>1: Partially onboarded.</description></item>
        /// <item><description>2: Onboarding failed.</description></item>
        /// <item><description>3: Onboarding.</description></item>
        /// <item><description>4: Not onboarded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("AttachState")]
        [Validation(Required=false)]
        public long? AttachState { get; set; }

        /// <summary>
        /// <para>The RASP probe onboarding switch. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ON: Enabled.</description></item>
        /// <item><description>OFF: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("AttachSwitch")]
        [Validation(Required=false)]
        public string AttachSwitch { get; set; }

        /// <summary>
        /// <para>The UUID of the ECS asset in Security Center. If both EcsUuID and HostIdList are specified, only records that meet both conditions are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("EcsUuID")]
        [Validation(Required=false)]
        public string EcsUuID { get; set; }

        /// <summary>
        /// <para>The host ID list. If both EcsUuID and HostIdList are specified, only records that meet both conditions are returned.</para>
        /// </summary>
        [NameInMap("HostIdList")]
        [Validation(Required=false)]
        public List<string> HostIdList { get; set; }

        /// <summary>
        /// <para>The RASP probe installation status. The value is a numeric string and has the same meaning as the response parameter InstallState. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Installed.</description></item>
        /// <item><description>1: Installing.</description></item>
        /// <item><description>2: Installation failed.</description></item>
        /// <item><description>3: Installation timed out.</description></item>
        /// <item><description>4: Uninstalled.</description></item>
        /// <item><description>5: Uninstalling.</description></item>
        /// <item><description>6: Uninstallation failed.</description></item>
        /// <item><description>7: Uninstallation timed out.</description></item>
        /// </list>
        /// <para>The list and count of host onboarding records are filtered based on this parameter. The list of SAE onboarding records is not filtered based on this parameter. If SaeAppId is specified, the SAE count is filtered based on this parameter. If SaeAppId is not specified, neither the merged SAE list nor the count is filtered based on this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("InstallState")]
        [Validation(Required=false)]
        public string InstallState { get; set; }

        /// <summary>
        /// <para>The instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Name</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The public IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>152.6.52.1</para>
        /// </summary>
        [NameInMap("InternetIp")]
        [Validation(Required=false)]
        public string InternetIp { get; set; }

        /// <summary>
        /// <para>The private IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("IntranetIp")]
        [Validation(Required=false)]
        public string IntranetIp { get; set; }

        /// <summary>
        /// <para>The compatibility parameter. This parameter does not affect the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Valid values: 1 to 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the Serverless App Engine (SAE) application under the current account. The application is not required to belong to the application group specified by ApplicationId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7171a6ca-d1cd-4928-8642-7d5cfe69****</para>
        /// </summary>
        [NameInMap("SaeAppId")]
        [Validation(Required=false)]
        public string SaeAppId { get; set; }

        /// <summary>
        /// <para>The name of the vendor to which the asset belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALIYUN</para>
        /// </summary>
        [NameInMap("VendorName")]
        [Validation(Required=false)]
        public string VendorName { get; set; }

    }

}
