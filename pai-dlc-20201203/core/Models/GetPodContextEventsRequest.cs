// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetPodContextEventsRequest : TeaModel {
        /// <summary>
        /// <para>The number of context events to retrieve before the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("BackLines")]
        [Validation(Required=false)]
        public int? BackLines { get; set; }

        /// <summary>
        /// <para>The number of context events to retrieve after the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("ForwardLines")]
        [Validation(Required=false)]
        public int? ForwardLines { get; set; }

        /// <summary>
        /// <para>The ID of the event, which is used to retrieve the related context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>event-example-001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The temporary token used for authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9*****</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
