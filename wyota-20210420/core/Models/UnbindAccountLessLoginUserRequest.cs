// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class UnbindAccountLessLoginUserRequest : TeaModel {
        /// <summary>
        /// <para>The serial number of the hardware terminal to dissociate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ODN49YQCPQYC****</para>
        /// </summary>
        [NameInMap("SerialNumber")]
        [Validation(Required=false)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// <para>The unique identifier of the terminal to dissociate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>04873D3898B51A7DF2455C1E1DC9****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
