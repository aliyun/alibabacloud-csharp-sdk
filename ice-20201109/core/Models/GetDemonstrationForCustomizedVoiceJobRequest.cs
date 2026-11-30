// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetDemonstrationForCustomizedVoiceJobRequest : TeaModel {
        /// <summary>
        /// <para>The demonstration scenario. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>story</b>: Story.</description></item>
        /// <item><description><b>interaction</b>: Interaction.</description></item>
        /// <item><description><b>navigation</b>: Navigation.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>story</para>
        /// </summary>
        [NameInMap("Scenario")]
        [Validation(Required=false)]
        public string Scenario { get; set; }

    }

}
