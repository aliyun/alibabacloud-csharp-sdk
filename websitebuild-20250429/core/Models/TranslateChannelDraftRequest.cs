// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class TranslateChannelDraftRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the channel draft.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>draft-789</para>
        /// </summary>
        [NameInMap("DraftId")]
        [Validation(Required=false)]
        public string DraftId { get; set; }

        /// <summary>
        /// <para>The expected version of the website draft. Set this parameter to 0 for the first request, and use the most recently retrieved value for subsequent requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpectedWebsiteDraftVersion")]
        [Validation(Required=false)]
        public long? ExpectedWebsiteDraftVersion { get; set; }

        /// <summary>
        /// <para>The ID of the target website for the current website draft.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261126000000000001</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

    }

}
