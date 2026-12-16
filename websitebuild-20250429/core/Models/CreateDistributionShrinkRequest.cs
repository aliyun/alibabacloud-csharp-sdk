// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class CreateDistributionShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The article ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>28733</para>
        /// </summary>
        [NameInMap("ArticleId")]
        [Validation(Required=false)]
        public string ArticleId { get; set; }

        /// <summary>
        /// <para>The list of selected channels.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Channels")]
        [Validation(Required=false)]
        public string ChannelsShrink { get; set; }

        /// <summary>
        /// <para>The target website ID for the current official website distribution. This does not change the ownership of the main draft, session, or plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS123456</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

    }

}
