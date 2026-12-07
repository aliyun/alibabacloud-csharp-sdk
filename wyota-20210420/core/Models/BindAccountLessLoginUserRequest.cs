// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class BindAccountLessLoginUserRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the user to be bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-001</para>
        /// </summary>
        [NameInMap("EndUserId")]
        [Validation(Required=false)]
        public string EndUserId { get; set; }

        /// <summary>
        /// <para>The serial number of the hardware terminal to which the passwordless logon user is to be bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ODN49YQCPQYC****</para>
        /// </summary>
        [NameInMap("SerialNumber")]
        [Validation(Required=false)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// <para>The unique identifier of the terminal to which the passwordless logon user is to be bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>04873D3898B51A7DF2455C1E1DC9****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
