// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class UpdateInstanceSettingsRequest : TeaModel {
        /// <summary>
        /// <para>The YML file configuration information of the instance.</para>
        /// </summary>
        [NameInMap("esConfig")]
        [Validation(Required=false)]
        public Dictionary<string, string> EsConfig { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, and you must ensure that the value is unique among different requests. The value can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to force the change.</para>
        /// </summary>
        [NameInMap("force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para>The change strategy for Elasticsearch, such as the change method during index updates, cluster upgrades, or service deployments. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>blue_green: Blue-green change. You can run two identical environments (blue and green) in parallel to achieve seamless switching.</description></item>
        /// <item><description>normal: In-place change. Changes are applied directly to the current environment (such as upgrades or scaling) without requiring additional resources.</description></item>
        /// <item><description>intelligent: Intelligent change. The system automatically analyzes the change type and environment status to dynamically select the optimal change method (blue-green change or in-place change).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("updateStrategy")]
        [Validation(Required=false)]
        public string UpdateStrategy { get; set; }

    }

}
