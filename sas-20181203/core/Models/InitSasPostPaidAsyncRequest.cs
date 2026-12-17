// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class InitSasPostPaidAsyncRequest : TeaModel {
        /// <summary>
        /// <para>The method for automatically binding protection to new assets. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Do not bind.</description></item>
        /// <item><description><b>1</b>: Bind only for the free edition.</description></item>
        /// <item><description><b>2</b>: Bind for both free and paid editions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoBind")]
        [Validation(Required=false)]
        public int? AutoBind { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically disable the service when the trial plan expires. A value of 1 indicates that the feature is enabled. A value of 0 indicates that the feature is disabled. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoCloseSwitch")]
        [Validation(Required=false)]
        public int? AutoCloseSwitch { get; set; }

        /// <summary>
        /// <para>The list of asset instances.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<InitSasPostPaidAsyncRequestInstances> Instances { get; set; }
        public class InitSasPostPaidAsyncRequestInstances : TeaModel {
            /// <summary>
            /// <para>The number of CPU cores of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("Cores")]
            [Validation(Required=false)]
            public int? Cores { get; set; }

            /// <summary>
            /// <para>The ID of the ECS instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-bp18ifsr1tu1dx39****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The region ID of the asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The UUID of the asset instance, which is the UUID of the Server Guard agent.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to retrieve this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1587bedb-fdb4-48c4-9330-****</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to activate the service as a trial. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Trial.</description></item>
        /// <item><description><b>false</b>: Official activation.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("IsTrial")]
        [Validation(Required=false)]
        public bool? IsTrial { get; set; }

    }

}
