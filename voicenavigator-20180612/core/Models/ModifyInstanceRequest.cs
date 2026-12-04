// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VoiceNavigator20180612.Models
{
    public class ModifyInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The maximum concurrency of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public long? Concurrency { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12f407b22cbe4890ac595f09985848d5</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample resource</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable subscription sharing at the current level. This setting is independent of the hybrid sharing setting, and valid script values are controlled by the corresponding setting of the parent instance. If this parameter is not specified, the value remains unchanged. An explicit value of false takes effect.</para>
        /// </summary>
        [NameInMap("SharedConcurrencyEnabled")]
        [Validation(Required=false)]
        public bool? SharedConcurrencyEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable hybrid sharing at the current level. This setting takes effect only for HYBRID, and valid script values are controlled by the corresponding setting of the parent instance. If this parameter is not specified, the value remains unchanged. An explicit value of false takes effect.</para>
        /// </summary>
        [NameInMap("SharedHybridConcurrencyEnabled")]
        [Validation(Required=false)]
        public bool? SharedHybridConcurrencyEnabled { get; set; }

    }

}
