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
        /// <para>The website selection request token. Keep this value unchanged for retries of the same request. The length must be 1 to 128 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>selection-01-f86b72f5</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The expected website draft version. Set this parameter to 0 for the first request, and use the most recently retrieved value for subsequent requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpectedWebsiteDraftVersion")]
        [Validation(Required=false)]
        public long? ExpectedWebsiteDraftVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to explicitly take over the automatic delivery of this website, which requires manual submission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("TakeOverWebsite")]
        [Validation(Required=false)]
        public bool? TakeOverWebsite { get; set; }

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
