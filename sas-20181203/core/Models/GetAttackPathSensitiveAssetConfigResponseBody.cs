// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAttackPathSensitiveAssetConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The configuration data of sensitive assets in the attack path.</para>
        /// </summary>
        [NameInMap("AttackPathSensitiveAssetConfig")]
        [Validation(Required=false)]
        public GetAttackPathSensitiveAssetConfigResponseBodyAttackPathSensitiveAssetConfig AttackPathSensitiveAssetConfig { get; set; }
        public class GetAttackPathSensitiveAssetConfigResponseBodyAttackPathSensitiveAssetConfig : TeaModel {
            /// <summary>
            /// <para>The list of cloud service assets in the attack path.</para>
            /// </summary>
            [NameInMap("AttackPathAssetList")]
            [Validation(Required=false)]
            public List<GetAttackPathSensitiveAssetConfigResponseBodyAttackPathSensitiveAssetConfigAttackPathAssetList> AttackPathAssetList { get; set; }
            public class GetAttackPathSensitiveAssetConfigResponseBodyAttackPathSensitiveAssetConfigAttackPathAssetList : TeaModel {
                /// <summary>
                /// <para>The subtype of the cloud service asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("AssetSubType")]
                [Validation(Required=false)]
                public int? AssetSubType { get; set; }

                /// <summary>
                /// <para>The type of the cloud service asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>17</para>
                /// </summary>
                [NameInMap("AssetType")]
                [Validation(Required=false)]
                public int? AssetType { get; set; }

                /// <summary>
                /// <para>The instance ID of the cloud service asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp174zui735kvf3v****</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The name of the cloud service asset instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The region ID of the cloud service asset instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The vendor of the cloud service asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("Vendor")]
                [Validation(Required=false)]
                public int? Vendor { get; set; }

            }

            /// <summary>
            /// <para>The ID of the sensitive asset setting for the attack path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apsac-123</para>
            /// </summary>
            [NameInMap("AttackPathSensitiveAssetConfigId")]
            [Validation(Required=false)]
            public string AttackPathSensitiveAssetConfigId { get; set; }

            /// <summary>
            /// <para>The configuration type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>asset_instance: Asset.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>asset_instance</para>
            /// </summary>
            [NameInMap("ConfigType")]
            [Validation(Required=false)]
            public string ConfigType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3956048F-9D73-5EDB-834B-4827BB48****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
