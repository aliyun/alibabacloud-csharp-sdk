// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220926.Models
{
    public class UpdateKeywordLibRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable the distance limit for combined words. If this parameter is not specified, the configuration is not modified.</para>
        /// </summary>
        [NameInMap("DistanceEnabled")]
        [Validation(Required=false)]
        public bool? DistanceEnabled { get; set; }

        /// <summary>
        /// <para>The distance between combined words, which is the maximum number of characters allowed between keywords in a combined word (&amp;). Valid values: 1 to 20000. This parameter takes effect only when DistanceEnabled is set to true. If this parameter is not specified, the configuration is not modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("DistanceValue")]
        [Validation(Required=false)]
        public int? DistanceValue { get; set; }

        /// <summary>
        /// <para>The ID of the keyword library.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom_6.2193748597</para>
        /// </summary>
        [NameInMap("LibId")]
        [Validation(Required=false)]
        public string LibId { get; set; }

        /// <summary>
        /// <para>The name of the keyword library.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test library</para>
        /// </summary>
        [NameInMap("LibName")]
        [Validation(Required=false)]
        public string LibName { get; set; }

        /// <summary>
        /// <para>The matching mode of the keyword library. A value of sentence indicates exact match, where a hit occurs only when the text is exactly the same as the keyword. A value of contain indicates inclusion match, where a hit occurs when the text contains the keyword. If this parameter is not specified, the configuration is not modified. The default value is contain.</para>
        /// 
        /// <b>Example:</b>
        /// <para>contain</para>
        /// </summary>
        [NameInMap("MatchMode")]
        [Validation(Required=false)]
        public string MatchMode { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The tenant code.</para>
        /// <list type="bullet">
        /// <item><description>desensitize: desensitization library.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desensitize</para>
        /// </summary>
        [NameInMap("TenantCode")]
        [Validation(Required=false)]
        public string TenantCode { get; set; }

    }

}
