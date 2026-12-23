// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class TextModerationRequest : TeaModel {
        /// <summary>
        /// <para>The service is offline and unavailable. The type of the moderation service. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>nickname_detection: user nicknames</description></item>
        /// <item><description>chat_detection: chat interactions</description></item>
        /// <item><description>comment_detection: feed comments</description></item>
        /// <item><description>pgc_detection: professionally generated content (PGC) for teaching materials</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>nickname_detection</para>
        /// </summary>
        [NameInMap("Service")]
        [Validation(Required=false)]
        public string Service { get; set; }

        /// <summary>
        /// <para>The set of parameters required by the moderation service. The value is a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;content&quot;:&quot;The map is still dark&quot;}</para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

    }

}
