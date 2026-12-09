// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class CreateClientsRequest : TeaModel {
        /// <summary>
        /// <para>The alert settings. A value of INHERITED specifies that the alerting method is the same as that of the backup vault.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INHERITED</para>
        /// </summary>
        [NameInMap("AlertSetting")]
        [Validation(Required=false)]
        public string AlertSetting { get; set; }

        /// <summary>
        /// <para>The client installation information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[  {    &quot;instanceId&quot;: &quot;i-bp116lr<b><b><b>te9q2&quot;,    &quot;accessKeyId&quot;: &quot;&quot;,    &quot;accessKeySecret&quot;: &quot;&quot;,    &quot;clusterId&quot;: &quot;cl-000csy09q</b></b></b>9rfz9&quot;,    &quot;sourceTypes&quot;: [      &quot;HANA&quot;    ]  },  {    &quot;instanceId&quot;: &quot;i-bp116lrux******hte9q4&quot;,    &quot;accessKeyId&quot;: &quot;&quot;,    &quot;accessKeySecret&quot;: &quot;&quot;,    &quot;clusterId&quot;: &quot;cl-000csy09q5094vw9rfz9&quot;,    &quot;sourceTypes&quot;: [      &quot;HANA&quot;    ]  }]</para>
        /// </summary>
        [NameInMap("ClientInfo")]
        [Validation(Required=false)]
        public string ClientInfo { get; set; }

        /// <summary>
        /// <para>The name of the RAM role created in the source account for cross-account backup managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hbrcrossrole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The cross-account backup type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SELF_ACCOUNT</b>: Backs up data within the current account.</description></item>
        /// <item><description><b>CROSS_ACCOUNT</b>: Backs up data across accounts.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CROSS_ACCOUNT</para>
        /// </summary>
        [NameInMap("CrossAccountType")]
        [Validation(Required=false)]
        public string CrossAccountType { get; set; }

        /// <summary>
        /// <para>The ID of the source account for cross-account backup managed by the current account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>158975xxxxx4625</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aekzvx7d3c4kpny</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to use HTTPS to transmit data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Uses HTTPS.</description></item>
        /// <item><description>false: Uses HTTP.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("UseHttps")]
        [Validation(Required=false)]
        public bool? UseHttps { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-0001ufe******kgm</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

    }

}
