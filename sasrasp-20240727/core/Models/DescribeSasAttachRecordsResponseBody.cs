// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasAttachRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of RASP probe access records, which can include host or SAE application access records.</para>
        /// </summary>
        [NameInMap("AccessList")]
        [Validation(Required=false)]
        public List<DescribeSasAttachRecordsResponseBodyAccessList> AccessList { get; set; }
        public class DescribeSasAttachRecordsResponseBodyAccessList : TeaModel {
            /// <summary>
            /// <para>The total number of accessed assets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1001</para>
            /// </summary>
            [NameInMap("AllAttachNum")]
            [Validation(Required=false)]
            public long? AllAttachNum { get; set; }

            /// <summary>
            /// <para>The type of the accessed asset. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>host: Host.</description></item>
            /// <item><description>sae: SAE application.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>host</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public string AssetType { get; set; }

            /// <summary>
            /// <para>The region ID of the accessed asset.</para>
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
            /// <item><description>0: All accessed.</description></item>
            /// <item><description>1: Partially accessed.</description></item>
            /// <item><description>2: Access failed.</description></item>
            /// <item><description>3: Accessing.</description></item>
            /// <item><description>4: Not accessed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AttachState")]
            [Validation(Required=false)]
            public long? AttachState { get; set; }

            /// <summary>
            /// <para>The RASP probe access switch. Valid values:</para>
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
            /// <para>The RASP probe installation message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("InstallMsg")]
            [Validation(Required=false)]
            public string InstallMsg { get; set; }

            /// <summary>
            /// <para>The RASP probe installation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Installation succeeded.</description></item>
            /// <item><description>1: Installing.</description></item>
            /// <item><description>2: Installation failed.</description></item>
            /// <item><description>3: Installation timed out.</description></item>
            /// <item><description>4: Uninstallation succeeded.</description></item>
            /// <item><description>5: Uninstalling.</description></item>
            /// <item><description>6: Uninstallation failed.</description></item>
            /// <item><description>7: Uninstallation timed out.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("InstallState")]
            [Validation(Required=false)]
            public long? InstallState { get; set; }

            /// <summary>
            /// <para>The instance name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs-arm</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The public IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>158.162.6.9</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120.0.0.1</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The number of successfully accessed assets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>998</para>
            /// </summary>
            [NameInMap("SuccessAttachNum")]
            [Validation(Required=false)]
            public long? SuccessAttachNum { get; set; }

            /// <summary>
            /// <para>The target ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1001</para>
            /// </summary>
            [NameInMap("TargetId")]
            [Validation(Required=false)]
            public string TargetId { get; set; }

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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DF0B5683-6BD3-5FDC-AC67-774F8414DF0A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of access records. When SAE records are involved, the filtering and merging rules for the list and count are not completely consistent. This value is not guaranteed to be equal to the total number of records counted according to the list rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
