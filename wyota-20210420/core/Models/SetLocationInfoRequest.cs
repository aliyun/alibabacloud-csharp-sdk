// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class SetLocationInfoRequest : TeaModel {
        /// <summary>
        /// <para>The location remark set for the terminal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("LocationInfo")]
        [Validation(Required=false)]
        public string LocationInfo { get; set; }

        /// <summary>
        /// <para>The serial number of the hardware terminal for which to set the location remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ODN49YQCPQYC****</para>
        /// </summary>
        [NameInMap("SerialNumber")]
        [Validation(Required=false)]
        public string SerialNumber { get; set; }

    }

}
