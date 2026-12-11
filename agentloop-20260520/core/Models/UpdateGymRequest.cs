// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class UpdateGymRequest : TeaModel {
        /// <summary>
        /// <para>The type-specific extended configuration. The configuration is merged by explicit subfields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The description of the gym. The description can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Linux gym for the Q&amp;A bot</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The desired O&amp;M state. Valid values: active, draining, and disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>draining</para>
        /// </summary>
        [NameInMap("desiredState")]
        [Validation(Required=false)]
        public string DesiredState { get; set; }

        /// <summary>
        /// <para>The display name of the gym. The name must be 1 to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Q&amp;A bot gym</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The optional idempotency token. The token can contain up to 64 ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gym-request-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
