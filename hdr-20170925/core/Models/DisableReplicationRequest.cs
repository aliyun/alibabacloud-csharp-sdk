// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DisableReplicationRequest : TeaModel {
        /// <summary>
        /// <para>Protected server ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000cvyfewfi6fzi9zoql</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}
