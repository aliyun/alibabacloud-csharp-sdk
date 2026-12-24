// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class RewriteChannelTitleRequest : TeaModel {
        /// <summary>
        /// <para>The channel draft ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7c80359e-835d-4871-a971-8400d008828b</para>
        /// </summary>
        [NameInMap("DraftId")]
        [Validation(Required=false)]
        public string DraftId { get; set; }

        /// <summary>
        /// <para>The expected version of the website draft. Set this parameter to 0 for the first request and use the most recently retrieved value for subsequent requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpectedWebsiteDraftVersion")]
        [Validation(Required=false)]
        public long? ExpectedWebsiteDraftVersion { get; set; }

        /// <summary>
        /// <para>The custom requirement specified by the user. This parameter is optional and accepts free text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Highlight the main features and keep the title concise and clear</para>
        /// </summary>
        [NameInMap("UserRequirement")]
        [Validation(Required=false)]
        public string UserRequirement { get; set; }

        /// <summary>
        /// <para>The ID of the target website corresponding to the current website draft.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261126000000000001</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

    }

}
