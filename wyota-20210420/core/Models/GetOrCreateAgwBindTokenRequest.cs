// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class GetOrCreateAgwBindTokenRequest : TeaModel {
        /// <summary>
        /// <para>The main business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

        /// <summary>
        /// <para>The ID of the terminal group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tg-example</para>
        /// </summary>
        [NameInMap("TerminalGroupId")]
        [Validation(Required=false)]
        public string TerminalGroupId { get; set; }

    }

}
