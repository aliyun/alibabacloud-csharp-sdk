// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class GetOrCreateInvitationCodeRequest : TeaModel {
        /// <summary>
        /// <para>The validity period in days from the current time. A value of -1 indicates that the code is permanently valid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpireDays")]
        [Validation(Required=false)]
        public int? ExpireDays { get; set; }

        /// <summary>
        /// <para>The validity period in minutes from the current time. A value of -1 indicates that the code is permanently valid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ExpireMinutes")]
        [Validation(Required=false)]
        public int? ExpireMinutes { get; set; }

        /// <summary>
        /// <para>The terminal group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tg-XXX</para>
        /// </summary>
        [NameInMap("TerminalGroupId")]
        [Validation(Required=false)]
        public string TerminalGroupId { get; set; }

        /// <summary>
        /// <para>The validity period type. If this parameter is not specified or is set to 1, the expiration time is calculated in days. If this parameter is set to 2, the expiration time is calculated in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}
