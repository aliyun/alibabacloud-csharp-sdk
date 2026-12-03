// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ChatSseHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>The credential used to verify the ownership of the AccessKey (AK) identity. This parameter is automatically injected by the POP gateway during request forwarding. Callers do not need to pass this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>auto-injected-by-pop</para>
        /// </summary>
        [NameInMap("AkProven")]
        [Validation(Required=false)]
        public string AkProven { get; set; }

        /// <summary>
        /// <para>The language of the reply. Valid values: zh-CN (default, Chinese) and en (English). Language values starting with en are processed as English. Values such as zh, zh-CN, zh-Hans, and zh-SG are processed as Chinese. Other values fall back to Chinese.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("x-acs-accept-language")]
        [Validation(Required=false)]
        public string XAcsAcceptLanguage { get; set; }

    }

}
