// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class MockSystemEventRequest : TeaModel {
        /// <summary>
        /// <para>The system event to simulate, passed as a JSON object string. Specify non-empty strings for <c>product</c> (the product code), <c>name</c> (the system event name, such as <c>Instance:StateChange</c>), and <c>resourceId</c> (the associated resource identifier). Provide a non-null <c>content</c> (the event details) based on the selected event. <c>regionId</c> specifies the ID of the region associated with the event, and <c>instanceName</c> specifies the name of the associated instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;product&quot;:&quot;ECS&quot;,&quot;name&quot;:&quot;Instance:StateChange&quot;,&quot;resourceId&quot;:&quot;acs:ecs:cn-hangzhou:1234567890123456:instance/i-bp1a2b3c4d5e6f7g8h9&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;instanceName&quot;:&quot;demo-instance&quot;,&quot;content&quot;:{&quot;resourceId&quot;:&quot;i-bp1a2b3c4d5e6f7g8h9&quot;,&quot;instanceName&quot;:&quot;demo-instance&quot;,&quot;state&quot;:&quot;Stopped&quot;}}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

    }

}
