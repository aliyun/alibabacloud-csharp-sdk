// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictFailure : TeaModel {
        /// <summary>
        /// <para>The security failure code during the detection phase, which is not an API call error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DETECTION_READ_TIMEOUT</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The general security failure description, which does not contain customer configurations, SQL statements, URLs, or credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The detection timed out while reading source data. Try again later</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
