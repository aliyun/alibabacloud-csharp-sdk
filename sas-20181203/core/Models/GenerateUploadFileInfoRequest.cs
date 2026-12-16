// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GenerateUploadFileInfoRequest : TeaModel {
        /// <summary>
        /// <para>The upload type. Default value: <b>Feedback</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Feedback</b>: Feedback upload.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Feedback</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
