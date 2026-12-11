// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetAuditConversionSourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The normalized ID of the conversion object.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster-A</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Indicates whether the object is included in the conversion list of the current type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Included.</description></item>
        /// <item><description>false: Not included. If no audit configuration exists, false is returned. This does not indicate that the object is online or the task is healthy.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("selected")]
        [Validation(Required=false)]
        public bool? Selected { get; set; }

    }

}
